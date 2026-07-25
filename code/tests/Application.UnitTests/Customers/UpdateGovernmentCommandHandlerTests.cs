using Application.Customers.Governments.Update;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class UpdateGovernmentCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenGovernmentDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new UpdateGovernmentCommandHandler(context, dateTimeProvider);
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

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_UpdateGovernmentAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        Guid governmentId = await SeedGovernmentAsync(context, tenantId);

        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new UpdateGovernmentCommandHandler(context, dateTimeProvider);
        var command = new UpdateGovernmentCommand
        {
            Id = governmentId,
            TenantId = tenantId,
            Status = "Inactive",
            Name = "Updated Department",
            Country = "USA",
            Department = "Updated",
            City = "Boston",
            Region = "Massachusetts",
            EstablishedYear = 1980,
            JurisdictionLevel = "State"
        };

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        Government government = await context.Governments.SingleAsync(g => g.Id == governmentId);
        government.Name.ShouldBe("Updated Department");
        government.JurisdictionLevel.ShouldBe("State");
        government.Modified.ShouldNotBeNull();
        government.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerUpdatedDomainEvent);
    }

    private static async Task<Guid> SeedGovernmentAsync(TestDbContext context, Guid tenantId)
    {
        var government = new Government
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Government,
            Name = "Original Department",
            Country = "GBR",
            Department = "Original",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 1950,
            JurisdictionLevel = "National"
        };

        context.Governments.Add(government);
        await context.SaveChangesAsync();

        return government.Id;
    }
}
