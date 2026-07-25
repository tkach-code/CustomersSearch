using Application.Customers.Companies.Create;
using Application.Customers.Companies.Delete;
using Application.Customers.Companies.Update;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Customers;

public sealed class CompanyValidatorsTests
{
    private readonly CreateCompanyCommandValidator _createValidator = new();
    private readonly UpdateCompanyCommandValidator _updateValidator = new();
    private readonly DeleteCompanyCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateValidator_Should_HaveError_WhenRegisteredNameIsEmpty()
    {
        var command = new CreateCompanyCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            RegisteredName = string.Empty,
            TradingName = "Acme",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        };

        TestValidationResult<CreateCompanyCommand> result = _createValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.RegisteredName);
    }

    [Fact]
    public void CreateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateCompanyCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            RegisteredName = "Acme Ltd",
            TradingName = "Acme",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        };

        TestValidationResult<CreateCompanyCommand> result = _createValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateValidator_Should_HaveError_WhenAnnualRevenueIsNegative()
    {
        var command = new UpdateCompanyCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            RegisteredName = "Acme Ltd",
            TradingName = "Acme",
            AnnualRevenue = -1m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        };

        TestValidationResult<UpdateCompanyCommand> result = _updateValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.AnnualRevenue);
    }

    [Fact]
    public void UpdateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateCompanyCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            RegisteredName = "Acme Ltd",
            TradingName = "Acme",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        };

        TestValidationResult<UpdateCompanyCommand> result = _updateValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteValidator_Should_HaveError_WhenIdIsEmpty()
    {
        var command = new DeleteCompanyCommand(Guid.Empty, Guid.NewGuid());

        TestValidationResult<DeleteCompanyCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Id);
    }

    [Fact]
    public void DeleteValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new DeleteCompanyCommand(Guid.NewGuid(), Guid.NewGuid());

        TestValidationResult<DeleteCompanyCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
