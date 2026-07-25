using Application.Customers.Companies.Create;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class CreateCompanyCommandHandlerTests : BaseHandlerTest
{
    private static CreateCompanyCommand Command => new()
    {
        TenantId = Guid.NewGuid(),
        Status = "Active",
        RegisteredName = "Acme Ltd",
        TradingName = "Acme",
        AnnualRevenue = 1000.50m,
        RegistrationNumber = "REG-1",
        CountryOfRegistration = "GBR"
    };

    [Fact]
    public async Task Handle_Should_PersistCompanyAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new CreateCompanyCommandHandler(context, dateTimeProvider);
        CreateCompanyCommand command = Command;

        Result<CreateCompanyResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        Company company = await context.Companies.SingleAsync(c => c.Id == result.Value.Id);
        company.TenantId.ShouldBe(command.TenantId);
        company.RegisteredName.ShouldBe("Acme Ltd");
        company.Type.ShouldBe(CustomerType.Company);
        company.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerCreatedDomainEvent);
    }
}
