using FluentValidation;

namespace Application.Customers.Companies.Create;

public class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty();
        RuleFor(c => c.Status).NotEmpty().MaximumLength(25);
        RuleFor(c => c.RegisteredName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.TradingName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.AnnualRevenue).GreaterThanOrEqualTo(0);
        RuleFor(c => c.RegistrationNumber).NotEmpty().MaximumLength(200);
        RuleFor(c => c.CountryOfRegistration).NotEmpty().MaximumLength(3);
        RuleFor(c => c.Email).MaximumLength(200);
        RuleFor(c => c.Telephone).MaximumLength(200);
    }
}
