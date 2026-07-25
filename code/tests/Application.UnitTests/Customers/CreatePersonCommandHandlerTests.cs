using Application.Customers.Persons.Create;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class CreatePersonCommandHandlerTests : BaseHandlerTest
{
    private static CreatePersonCommand Command => new()
    {
        TenantId = Guid.NewGuid(),
        Status = "Active",
        FirstName = "Ada",
        LastName = "Lovelace"
    };

    [Fact]
    public async Task Handle_Should_PersistPersonAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new CreatePersonCommandHandler(context, dateTimeProvider);
        CreatePersonCommand command = Command;

        Result<CreatePersonResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        Person person = await context.Persons.SingleAsync(p => p.Id == result.Value.Id);
        person.TenantId.ShouldBe(command.TenantId);
        person.FirstName.ShouldBe("Ada");
        person.LastName.ShouldBe("Lovelace");
        person.Type.ShouldBe(CustomerType.Person);
        person.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerCreatedDomainEvent);
    }
}
