using Application.Customers.Schools.Create;
using Application.Customers.Schools.Delete;
using Application.Customers.Schools.Update;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Customers;

public sealed class SchoolValidatorsTests
{
    private readonly CreateSchoolCommandValidator _createValidator = new();
    private readonly UpdateSchoolCommandValidator _updateValidator = new();
    private readonly DeleteSchoolCommandValidator _deleteValidator = new();

    [Fact]
    public void CreateValidator_Should_HaveError_WhenNameIsEmpty()
    {
        var command = new CreateSchoolCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = string.Empty,
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        };

        TestValidationResult<CreateSchoolCommand> result = _createValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Fact]
    public void CreateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new CreateSchoolCommand
        {
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = "Test University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        };

        TestValidationResult<CreateSchoolCommand> result = _createValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateValidator_Should_HaveError_WhenFoundedYearIsNotPositive()
    {
        var command = new UpdateSchoolCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = "Test University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 0,
            AccreditationStatus = "Accredited"
        };

        TestValidationResult<UpdateSchoolCommand> result = _updateValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.FoundedYear);
    }

    [Fact]
    public void UpdateValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new UpdateSchoolCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Name = "Test University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        };

        TestValidationResult<UpdateSchoolCommand> result = _updateValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteValidator_Should_HaveError_WhenIdIsEmpty()
    {
        var command = new DeleteSchoolCommand(Guid.Empty, Guid.NewGuid());

        TestValidationResult<DeleteSchoolCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Id);
    }

    [Fact]
    public void DeleteValidator_Should_NotHaveErrors_WhenCommandIsValid()
    {
        var command = new DeleteSchoolCommand(Guid.NewGuid(), Guid.NewGuid());

        TestValidationResult<DeleteSchoolCommand> result = _deleteValidator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
