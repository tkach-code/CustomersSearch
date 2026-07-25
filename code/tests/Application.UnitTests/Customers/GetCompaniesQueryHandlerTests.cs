using Application.Abstractions.Caching;
using Application.Customers.Companies.Get;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetCompaniesQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnOnlyCompaniesForTenant()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();

        context.Companies.Add(new Company
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Company,
            RegisteredName = "Acme Ltd",
            TradingName = "Acme",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        });
        context.Companies.Add(new Company
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Company,
            RegisteredName = "Other Ltd",
            TradingName = "Other",
            AnnualRevenue = 200m,
            RegistrationNumber = "REG-2",
            CountryOfRegistration = "USA"
        });
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<List<CompanyResponse>>();
        var handler = new GetCompaniesQueryHandler(context, cache);
        var query = new GetCompaniesQuery(tenantId);

        Result<List<CompanyResponse>> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
        result.Value.Single().RegisteredName.ShouldBe("Acme Ltd");
    }
}
