using Microsoft.EntityFrameworkCore;
using SmartFhir.Infrastructure.Data;
using SmartFhir.Infrastructure.Data.Entities;

namespace SmartFhir.Infrastructure.Repositories;

public class FhirRepository : IFhirRepository
{
    private readonly FhirDbContext _context;

    public FhirRepository(FhirDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<FhirResourceEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.FhirResources
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);
    }

    public async Task<IEnumerable<FhirResourceEntity>> SearchAsync(
        string resourceType,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FhirResources.AsNoTracking();

        query = query.Where(r => r.ResourceType == resourceType);

        if (!includeDeleted)
        {
            query = query.Where(r => !r.IsDeleted);
        }

        return await query
            .OrderByDescending(r => r.LastUpdated)
            .ToListAsync(cancellationToken);
    }

    public async Task<FhirResourceEntity> CreateAsync(
        FhirResourceEntity entity,
        CancellationToken cancellationToken = default)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        if (entity.Id == Guid.Empty)
            entity.Id = Guid.NewGuid();
        
        entity.Version = 1;
        entity.LastUpdated = DateTime.UtcNow;
        entity.IsDeleted = false;

        await _context.FhirResources.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<FhirResourceEntity> UpdateAsync(
        FhirResourceEntity entity,
        CancellationToken cancellationToken = default)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var existing = await _context.FhirResources
            .FirstOrDefaultAsync(r => r.Id == entity.Id, cancellationToken);

        if (existing == null)
            throw new InvalidOperationException($"Resource with ID {entity.Id} not found.");

        if (entity.Version != existing.Version + 1)
            throw new InvalidOperationException(
                $"Version conflict for resource {entity.Id}: expected version {existing.Version + 1}, got {entity.Version}.");

        existing.ResourceJson = entity.ResourceJson;
        existing.Version = entity.Version;
        existing.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return existing;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.FhirResources
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (entity == null)
            throw new InvalidOperationException($"Resource with ID {id} not found.");

        entity.IsDeleted = true;
        entity.LastUpdated = DateTime.UtcNow;
        entity.Version++;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
