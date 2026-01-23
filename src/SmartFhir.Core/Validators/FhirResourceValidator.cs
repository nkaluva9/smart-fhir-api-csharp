using FluentValidation;
using Hl7.Fhir.Model;

namespace SmartFhir.Core.Validators;

public class FhirResourceValidator : AbstractValidator<Resource>
{
    public FhirResourceValidator()
    {
        RuleFor(x => x)
            .NotNull()
            .WithMessage("Resource cannot be null");

        RuleFor(x => x.TypeName)
            .NotEmpty()
            .WithMessage("Resource type is required");

        RuleFor(x => x.Id)
            .NotEmpty()
            .When(x => x != null)
            .WithMessage("Resource ID is required for validation");
    }
}
