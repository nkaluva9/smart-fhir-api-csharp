using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartFhir.Infrastructure.Data.Entities;

namespace SmartFhir.Infrastructure.Data.Configurations;

public class FhirResourceEntityConfiguration : IEntityTypeConfiguration<FhirResourceEntity>
{
    public void Configure(EntityTypeBuilder<FhirResourceEntity> builder)
    {
        builder.ToTable("fhir_resources");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(e => e.ResourceType)
            .HasColumnName("resource_type")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(e => e.ResourceJson)
            .HasColumnName("resource_json")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(e => e.Version)
            .HasColumnName("version")
            .IsRequired();

        builder.Property(e => e.LastUpdated)
            .HasColumnName("last_updated")
            .IsRequired();

        builder.Property(e => e.IsDeleted)
            .HasColumnName("is_deleted")
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(e => e.ResourceType)
            .HasDatabaseName("ix_fhir_resources_resource_type");

        builder.HasIndex(e => e.LastUpdated)
            .HasDatabaseName("ix_fhir_resources_last_updated");

        builder.HasIndex(e => e.IsDeleted)
            .HasDatabaseName("ix_fhir_resources_is_deleted");

        builder.HasIndex(e => new { e.ResourceType, e.IsDeleted })
            .HasDatabaseName("ix_fhir_resources_resource_type_is_deleted");
    }
}
