using Application.Customers.Schools.Update;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class UpdateSchoolCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenSchoolDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new UpdateSchoolCommandHandler(context, dateTimeProvider);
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

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_UpdateSchoolAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        Guid schoolId = await SeedSchoolAsync(context, tenantId);

        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new UpdateSchoolCommandHandler(context, dateTimeProvider);
        var command = new UpdateSchoolCommand
        {
            Id = schoolId,
            TenantId = tenantId,
            Status = "Inactive",
            Name = "Updated University",
            StudentsNumber = 200,
            Country = "USA",
            City = "Boston",
            FoundedYear = 1950,
            AccreditationStatus = "Pending"
        };

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        School school = await context.Schools.SingleAsync(e => e.Id == schoolId);
        school.Name.ShouldBe("Updated University");
        school.StudentsNumber.ShouldBe(200);
        school.Modified.ShouldNotBeNull();
        school.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerUpdatedDomainEvent);
    }

    private static async Task<Guid> SeedSchoolAsync(TestDbContext context, Guid tenantId)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.School,
            Name = "Original University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        };

        context.Schools.Add(school);
        await context.SaveChangesAsync();

        return school.Id;
    }
}
