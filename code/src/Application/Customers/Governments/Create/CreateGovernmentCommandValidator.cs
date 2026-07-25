using FluentValidation;

namespace Application.Customers.Governments.Create;

public class CreateGovernmentCommandValidator : AbstractValidator<CreateGovernmentCommand>
{
    public CreateGovernmentCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty();
        RuleFor(c => c.Status).NotEmpty().MaximumLength(25);
        RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Country).NotEmpty().MaximumLength(3);
        RuleFor(c => c.Department).NotEmpty().MaximumLength(200);
        RuleFor(c => c.City).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Region).NotEmpty().MaximumLength(100);
        RuleFor(c => c.EstablishedYear).GreaterThan(0);
        RuleFor(c => c.JurisdictionLevel).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Website).MaximumLength(200);
    }
}
