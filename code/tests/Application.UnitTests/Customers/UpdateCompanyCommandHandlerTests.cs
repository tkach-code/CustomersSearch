using Application.Customers.Companies.Update;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class UpdateCompanyCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenCompanyDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new UpdateCompanyCommandHandler(context, dateTimeProvider);
        var command = new UpdateCompanyCommand
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            RegisteredName = "Acme Ltd",
            TradingName = "Acme",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        };

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_UpdateCompanyAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        Guid companyId = await SeedCompanyAsync(context, tenantId);

        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new UpdateCompanyCommandHandler(context, dateTimeProvider);
        var command = new UpdateCompanyCommand
        {
            Id = companyId,
            TenantId = tenantId,
            Status = "Inactive",
            RegisteredName = "Updated Ltd",
            TradingName = "Updated",
            AnnualRevenue = 500m,
            RegistrationNumber = "REG-2",
            CountryOfRegistration = "USA"
        };

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        Company company = await context.Companies.SingleAsync(c => c.Id == companyId);
        company.RegisteredName.ShouldBe("Updated Ltd");
        company.AnnualRevenue.ShouldBe(500m);
        company.Modified.ShouldNotBeNull();
        company.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerUpdatedDomainEvent);
    }

    private static async Task<Guid> SeedCompanyAsync(TestDbContext context, Guid tenantId)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Company,
            RegisteredName = "Original Ltd",
            TradingName = "Original",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-0",
            CountryOfRegistration = "GBR"
        };

        context.Companies.Add(company);
        await context.SaveChangesAsync();

        return company.Id;
    }
}
