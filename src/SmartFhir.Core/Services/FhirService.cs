using FluentValidation;
using Hl7.Fhir.Model;
using Hl7.Fhir.Serialization;
using SmartFhir.Core.Models;
using SmartFhir.Infrastructure.Data.Entities;
using SmartFhir.Infrastructure.Repositories;
using Task = System.Threading.Tasks.Task;

namespace SmartFhir.Core.Services;

public class FhirService : IFhirService
{
    private readonly IFhirRepository _repository;
    private readonly IValidator<Resource> _validator;
    private readonly FhirJsonParser _parser;
    private readonly FhirJsonSerializer _serializer;

    public FhirService(IFhirRepository repository, IValidator<Resource> validator)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(validator);
        
        _repository = repository;
        _validator = validator;
        _parser = new FhirJsonParser();
        _serializer = new FhirJsonSerializer();
    }

    public async Task<Resource?> GetResourceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null)
        {
            return null;
        }

        return _parser.Parse<Resource>(entity.ResourceJson);
    }

    public async Task<Bundle> SearchResourcesAsync(SearchParameters parameters, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        
        if (string.IsNullOrWhiteSpace(parameters.ResourceType))
        {
            throw new ArgumentException("ResourceType is required for search", nameof(parameters));
        }

        var entities = await _repository.SearchAsync(
            parameters.ResourceType,
            includeDeleted: false,
            cancellationToken);

        var allResources = entities
            .Select(e => _parser.Parse<Resource>(e.ResourceJson))
            .ToList();

        var pagedResources = allResources
            .Skip(parameters.Offset)
            .Take(parameters.Count)
            .ToList();

        var bundle = new Bundle
        {
            Type = Bundle.BundleType.Searchset,
            Total = allResources.Count,
            Entry = pagedResources.Select(r => new Bundle.EntryComponent
            {
                Resource = r,
                FullUrl = $"{r.TypeName}/{r.Id}",
                Search = new Bundle.SearchComponent
                {
                    Mode = Bundle.SearchEntryMode.Match
                }
            }).ToList()
        };

        AddPaginationLinks(bundle, parameters, allResources.Count);

        return bundle;
    }

    public async Task<Resource> CreateResourceAsync(string resourceJson, CancellationToken cancellationToken = default)
    {
        var resource = _parser.Parse<Resource>(resourceJson);
        
        var validationResult = await _validator.ValidateAsync(resource, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        resource.Id = Guid.NewGuid().ToString();
        resource.Meta = new Meta
        {
            VersionId = "1",
            LastUpdated = DateTimeOffset.UtcNow
        };

        var entity = new FhirResourceEntity
        {
            Id = Guid.Parse(resource.Id),
            ResourceType = resource.TypeName,
            ResourceJson = _serializer.SerializeToString(resource),
            Version = 1,
            LastUpdated = DateTime.UtcNow,
            IsDeleted = false
        };

        await _repository.CreateAsync(entity, cancellationToken);

        return resource;
    }

    public async Task<Resource> UpdateResourceAsync(Guid id, string resourceJson, CancellationToken cancellationToken = default)
    {
        var existingEntity = await _repository.GetByIdAsync(id, cancellationToken);
        if (existingEntity == null || existingEntity.IsDeleted)
        {
            throw new InvalidOperationException($"Resource with ID {id} not found");
        }

        var resource = _parser.Parse<Resource>(resourceJson);
        
        var validationResult = await _validator.ValidateAsync(resource, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        if (resource.TypeName != existingEntity.ResourceType)
        {
            throw new InvalidOperationException($"Resource type mismatch: expected {existingEntity.ResourceType}, got {resource.TypeName}");
        }

        resource.Id = id.ToString();
        var newVersion = existingEntity.Version + 1;
        resource.Meta = new Meta
        {
            VersionId = newVersion.ToString(),
            LastUpdated = DateTimeOffset.UtcNow
        };

        existingEntity.ResourceJson = _serializer.SerializeToString(resource);
        existingEntity.Version = newVersion;
        existingEntity.LastUpdated = DateTime.UtcNow;

        await _repository.UpdateAsync(existingEntity, cancellationToken);

        return resource;
    }

    public async Task DeleteResourceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null || entity.IsDeleted)
        {
            throw new InvalidOperationException($"Resource with ID {id} not found");
        }

        await _repository.DeleteAsync(id, cancellationToken);
    }

    private void AddPaginationLinks(Bundle bundle, SearchParameters parameters, int totalCount)
    {
        bundle.Link = new List<Bundle.LinkComponent>
        {
            new Bundle.LinkComponent
            {
                Relation = "self",
                Url = BuildSearchUrl(parameters)
            }
        };

        if (parameters.Offset > 0)
        {
            var prevOffset = Math.Max(0, parameters.Offset - parameters.Count);
            var prevParams = new SearchParameters
            {
                ResourceType = parameters.ResourceType,
                Count = parameters.Count,
                Offset = prevOffset,
                Filters = parameters.Filters
            };
            bundle.Link.Add(new Bundle.LinkComponent
            {
                Relation = "previous",
                Url = BuildSearchUrl(prevParams)
            });
        }

        if (parameters.Offset + parameters.Count < totalCount)
        {
            var nextOffset = parameters.Offset + parameters.Count;
            var nextParams = new SearchParameters
            {
                ResourceType = parameters.ResourceType,
                Count = parameters.Count,
                Offset = nextOffset,
                Filters = parameters.Filters
            };
            bundle.Link.Add(new Bundle.LinkComponent
            {
                Relation = "next",
                Url = BuildSearchUrl(nextParams)
            });
        }
    }

    private string BuildSearchUrl(SearchParameters parameters)
    {
        var queryParams = new List<string>
        {
            $"_count={parameters.Count}",
            $"_offset={parameters.Offset}"
        };

        foreach (var filter in parameters.Filters)
        {
            queryParams.Add($"{Uri.EscapeDataString(filter.Key)}={Uri.EscapeDataString(filter.Value)}");
        }

        return $"{parameters.ResourceType}?{string.Join("&", queryParams)}";
    }
}
