using FluentValidation;
using Hl7.Fhir.Model;
using SmartFhir.Core.Models;
using SmartFhir.Core.Validators;
using Task = System.Threading.Tasks.Task;

namespace SmartFhir.Core.Tests;

public class FhirResourceValidatorTests
{
    private readonly FhirResourceValidator _validator = new();

    [Fact]
    public async Task ValidateAsync_PatientWithTypeName_IsValid()
    {
        var patient = new Patient { Id = Guid.NewGuid().ToString() };

        var result = await _validator.ValidateAsync(patient);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_PatientWithoutId_IsValid()
    {
        // IDs are server-assigned after validation; resources without IDs must pass
        var patient = new Patient();

        var result = await _validator.ValidateAsync(patient);

        Assert.True(result.IsValid);
        Assert.DoesNotContain(result.Errors, e => e.PropertyName == nameof(patient.Id));
    }

    [Fact]
    public async Task ValidateAsync_PatientWithId_IsValid()
    {
        var patient = new Patient { Id = Guid.NewGuid().ToString() };

        var result = await _validator.ValidateAsync(patient);

        Assert.True(result.IsValid);
    }
}

public class SearchParametersTests
{
    [Fact]
    public void SearchParameters_DefaultValues_AreCorrect()
    {
        var parameters = new SearchParameters();

        Assert.Equal(20, parameters.Count);
        Assert.Equal(0, parameters.Offset);
        Assert.NotNull(parameters.Filters);
        Assert.Empty(parameters.Filters);
        Assert.Null(parameters.ResourceType);
    }

    [Fact]
    public void SearchParameters_FiltersInitialized_CanAddEntries()
    {
        var parameters = new SearchParameters();
        parameters.Filters["name"] = "John";

        Assert.Single(parameters.Filters);
        Assert.Equal("John", parameters.Filters["name"]);
    }
}