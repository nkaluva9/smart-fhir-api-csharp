namespace SmartFhir.Infrastructure.Data.Entities;

public class FhirResourceEntity
{
    public Guid Id { get; set; }
    public required string ResourceType { get; set; }
    public required string ResourceJson { get; set; }
    public int Version { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool IsDeleted { get; set; }
}
