using FluentValidation;

namespace Application.Customers.Persons.Create;

public class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator()
    {
        RuleFor(c => c.TenantId).NotEmpty();
        RuleFor(c => c.Status).NotEmpty().MaximumLength(25);
        RuleFor(c => c.FirstName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.MiddleName).MaximumLength(200);
        RuleFor(c => c.LastName).NotEmpty().MaximumLength(200);
        RuleFor(c => c.CountryOfResidence).MaximumLength(3);
        RuleFor(c => c.EmailAddress).MaximumLength(254);
        RuleFor(c => c.Telephone).MaximumLength(50);
        RuleFor(c => c.NationalIdentificationNumber).MaximumLength(50);
    }
}
