using SmartFhir.Infrastructure.Data.Entities;

namespace SmartFhir.Infrastructure.Repositories;

public interface IFhirRepository
{
    Task<FhirResourceEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IEnumerable<FhirResourceEntity>> SearchAsync(
        string resourceType,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default);
    
    Task<FhirResourceEntity> CreateAsync(
        FhirResourceEntity entity,
        CancellationToken cancellationToken = default);
    
    Task<FhirResourceEntity> UpdateAsync(
        FhirResourceEntity entity,
        CancellationToken cancellationToken = default);
    
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
