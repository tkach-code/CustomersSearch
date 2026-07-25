using Application.Customers.Persons.Update;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class UpdatePersonCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenPersonDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new UpdatePersonCommandHandler(context, dateTimeProvider);
        var command = new UpdatePersonCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            FirstName = "Ada",
            LastName = "Lovelace"
        };

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_UpdatePersonAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        Guid personId = await SeedPersonAsync(context, tenantId);

        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new UpdatePersonCommandHandler(context, dateTimeProvider);
        var command = new UpdatePersonCommand
        {
            Id = personId,
            TenantId = tenantId,
            Status = "Inactive",
            FirstName = "Grace",
            LastName = "Hopper"
        };

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        Person person = await context.Persons.SingleAsync(p => p.Id == personId);
        person.Status.ShouldBe("Inactive");
        person.FirstName.ShouldBe("Grace");
        person.LastName.ShouldBe("Hopper");
        person.Modified.ShouldNotBeNull();
        person.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerUpdatedDomainEvent);
    }

    private static async Task<Guid> SeedPersonAsync(TestDbContext context, Guid tenantId)
    {
        var person = new Person
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Person,
            FirstName = "Original",
            LastName = "Name"
        };

        context.Persons.Add(person);
        await context.SaveChangesAsync();

        return person.Id;
    }
}
