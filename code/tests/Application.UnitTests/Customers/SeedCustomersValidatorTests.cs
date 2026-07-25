using Application.Customers.Seed;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Customers;

public sealed class SeedCustomersValidatorTests
{
    private readonly SeedCustomersCommandValidator _validator = new();

    [Fact]
    public void Validator_Should_HaveError_WhenAllCountsAreZero()
    {
        var command = new SeedCustomersCommand();

        TestValidationResult<SeedCustomersCommand> result = _validator.TestValidate(command);

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Validator_Should_HaveError_WhenACountIsNegative()
    {
        var command = new SeedCustomersCommand { Persons = -1 };

        TestValidationResult<SeedCustomersCommand> result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Persons);
    }

    [Fact]
    public void Validator_Should_HaveError_WhenACountExceedsMaximum()
    {
        var command = new SeedCustomersCommand { Companies = 50_001 };

        TestValidationResult<SeedCustomersCommand> result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Companies);
    }

    [Fact]
    public void Validator_Should_NotHaveErrors_WhenAtLeastOnePositiveCountWithinLimits()
    {
        var command = new SeedCustomersCommand
        {
            Persons = 5,
            Companies = 5,
            Schools = 5,
            Governments = 5
        };

        TestValidationResult<SeedCustomersCommand> result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
