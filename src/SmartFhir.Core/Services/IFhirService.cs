using Hl7.Fhir.Model;
using SmartFhir.Core.Models;
using Task = System.Threading.Tasks.Task;

namespace SmartFhir.Core.Services;

public interface IFhirService
{
    Task<Resource?> GetResourceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<Bundle> SearchResourcesAsync(SearchParameters parameters, CancellationToken cancellationToken = default);
    
    Task<Resource> CreateResourceAsync(string resourceJson, CancellationToken cancellationToken = default);
    
    Task<Resource> UpdateResourceAsync(Guid id, string resourceJson, CancellationToken cancellationToken = default);
    
    Task DeleteResourceAsync(Guid id, CancellationToken cancellationToken = default);
}
