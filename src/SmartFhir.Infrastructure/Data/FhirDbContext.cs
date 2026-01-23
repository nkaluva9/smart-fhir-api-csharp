using Microsoft.EntityFrameworkCore;
using SmartFhir.Infrastructure.Data.Entities;

namespace SmartFhir.Infrastructure.Data;

public class FhirDbContext : DbContext
{
    public FhirDbContext(DbContextOptions<FhirDbContext> options) : base(options)
    {
    }

    public DbSet<FhirResourceEntity> FhirResources => Set<FhirResourceEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FhirDbContext).Assembly);
    }
}
