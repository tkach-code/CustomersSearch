using Application.Abstractions.Caching;
using Application.Customers.Companies.GetById;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetCompanyByIdQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenCompanyDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        ICustomerCache cache = CreatePassthroughCustomerCache<CompanyResponse>();

        var handler = new GetCompanyByIdQueryHandler(context, cache);
        var query = new GetCompanyByIdQuery(Guid.NewGuid(), Guid.NewGuid());

        Result<CompanyResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(query.Id));
    }

    [Fact]
    public async Task Handle_Should_ReturnCompany_WhenFound()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var company = new Company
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
        };
        context.Companies.Add(company);
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<CompanyResponse>();
        var handler = new GetCompanyByIdQueryHandler(context, cache);
        var query = new GetCompanyByIdQuery(company.Id, tenantId);

        Result<CompanyResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.RegisteredName.ShouldBe("Acme Ltd");
    }
}
