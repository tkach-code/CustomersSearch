using Application.Customers.Governments.Create;
using Application.Customers.Governments.Delete;
using Application.Customers.Governments.Update;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Customers;

public sealed class GovernmentValidatorsTests
{
    private readonly CreateGovernmentCommandValidator _createValidator = new();
    private readonly UpdateGovernmentCommandValidator _updateValidator = new();
    private readonly DeleteGovernmentCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateValidator_Should_HaveError_WhenNameIsEmpty()
    {
        var command = new CreateGovernmentCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = string.Empty,
            Country = "GBR",
            Department = "Testing",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 1950,
            JurisdictionLevel = "National"
        };

        TestValidationResult<CreateGovernmentCommand> result = _createValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Fact]
    public void CreateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateGovernmentCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = "Test Department",
            Country = "GBR",
            Department = "Testing",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 1950,
            JurisdictionLevel = "National"
        };

        TestValidationResult<CreateGovernmentCommand> result = _createValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateValidator_Should_HaveError_WhenEstablishedYearIsNotPositive()
    {
        var command = new UpdateGovernmentCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = "Test Department",
            Country = "GBR",
            Department = "Testing",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 0,
            JurisdictionLevel = "National"
        };

        TestValidationResult<UpdateGovernmentCommand> result = _updateValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.EstablishedYear);
    }

    [Fact]
    public void UpdateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateGovernmentCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = "Test Department",
            Country = "GBR",
            Department = "Testing",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 1950,
            JurisdictionLevel = "National"
        };

        TestValidationResult<UpdateGovernmentCommand> result = _updateValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteValidator_Should_HaveError_WhenIdIsEmpty()
    {
        var command = new DeleteGovernmentCommand(Guid.Empty, Guid.NewGuid());

        TestValidationResult<DeleteGovernmentCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Id);
    }

    [Fact]
    public void DeleteValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new DeleteGovernmentCommand(Guid.NewGuid(), Guid.NewGuid());

        TestValidationResult<DeleteGovernmentCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
