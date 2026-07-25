using Application.Customers.Persons.Create;
using Application.Customers.Persons.Delete;
using Application.Customers.Persons.Update;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Customers;

public sealed class PersonValidatorsTests
{
    private readonly CreatePersonCommandValidator _createValidator = new();
    private readonly UpdatePersonCommandValidator _updateValidator = new();
    private readonly DeletePersonCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateValidator_Should_HaveError_WhenFirstNameIsEmpty()
    {
        var command = new CreatePersonCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            FirstName = string.Empty,
            LastName = "Lovelace"
        };

        TestValidationResult<CreatePersonCommand> result = _createValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.FirstName);
    }

    [Fact]
    public void CreateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreatePersonCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            FirstName = "Ada",
            LastName = "Lovelace"
        };

        TestValidationResult<CreatePersonCommand> result = _createValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateValidator_Should_HaveError_WhenLastNameIsEmpty()
    {
        var command = new UpdatePersonCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            FirstName = "Ada",
            LastName = string.Empty
        };

        TestValidationResult<UpdatePersonCommand> result = _updateValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.LastName);
    }

    [Fact]
    public void UpdateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdatePersonCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            FirstName = "Ada",
            LastName = "Lovelace"
        };

        TestValidationResult<UpdatePersonCommand> result = _updateValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteValidator_Should_HaveError_WhenIdIsEmpty()
    {
        var command = new DeletePersonCommand(Guid.Empty, Guid.NewGuid());

        TestValidationResult<DeletePersonCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Id);
    }

    [Fact]
    public void DeleteValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new DeletePersonCommand(Guid.NewGuid(), Guid.NewGuid());

        TestValidationResult<DeletePersonCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
