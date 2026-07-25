using Application.Customers.Schools.Delete;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class DeleteSchoolCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenSchoolDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        var handler = new DeleteSchoolCommandHandler(context);
        var command = new DeleteSchoolCommand(Guid.NewGuid(), Guid.NewGuid());

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_RemoveSchool_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var school = new School
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.School,
            Name = "Test University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        };
        context.Schools.Add(school);
        await context.SaveChangesAsync();

        var handler = new DeleteSchoolCommandHandler(context);
        var command = new DeleteSchoolCommand(school.Id, tenantId);

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        bool stillExists = await context.Schools.AnyAsync(e => e.Id == school.Id);
        stillExists.ShouldBeFalse();
    }
}
