using FluentValidation;

namespace Application.Customers.Seed;

public class SeedCustomersCommandValidator : AbstractValidator<SeedCustomersCommand>
{
    private const int MaxPerType = 50_000;

    public SeedCustomersCommandValidator()
    {
        RuleFor(c => c.Persons).InclusiveBetween(0, MaxPerType);
        RuleFor(c => c.Companies).InclusiveBetween(0, MaxPerType);
        RuleFor(c => c.Schools).InclusiveBetween(0, MaxPerType);
        RuleFor(c => c.Governments).InclusiveBetween(0, MaxPerType);

        RuleFor(c => c)
            .Must(c => c.Persons + c.Companies + c.Schools + c.Governments > 0)
            .WithMessage("At least one customer count must be greater than zero.");
    }
}
