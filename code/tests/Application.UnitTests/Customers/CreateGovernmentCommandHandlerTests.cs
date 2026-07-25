using Application.Customers.Governments.Create;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class CreateGovernmentCommandHandlerTests : BaseHandlerTest
{
    private static CreateGovernmentCommand Command => new()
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

    [Fact]
    public async Task Handle_Should_PersistGovernmentAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new CreateGovernmentCommandHandler(context, dateTimeProvider);
        CreateGovernmentCommand command = Command;

        Result<CreateGovernmentResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        Government government = await context.Governments.SingleAsync(g => g.Id == result.Value.Id);
        government.TenantId.ShouldBe(command.TenantId);
        government.Name.ShouldBe("Test Department");
        government.Type.ShouldBe(CustomerType.Government);
        government.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerCreatedDomainEvent);
    }
}
