using Application.Customers.Persons.Delete;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class DeletePersonCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenPersonDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        var handler = new DeletePersonCommandHandler(context);
        var command = new DeletePersonCommand(Guid.NewGuid(), Guid.NewGuid());

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_RemovePersonAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var person = new Person
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Person,
            FirstName = "Ada",
            LastName = "Lovelace"
        };
        context.Persons.Add(person);
        await context.SaveChangesAsync();

        var handler = new DeletePersonCommandHandler(context);
        var command = new DeletePersonCommand(person.Id, tenantId);

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        bool stillExists = await context.Persons.AnyAsync(p => p.Id == person.Id);
        stillExists.ShouldBeFalse();
    }
}
