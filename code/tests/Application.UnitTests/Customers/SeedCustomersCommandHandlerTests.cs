using Application.Customers.Seed;
using Application.UnitTests.Abstractions;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SeedCustomersCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_GenerateRequestedCustomers_AndReportTotals()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();

        var command = new SeedCustomersCommand
        {
            Persons = 2,
            Companies = 3,
            Schools = 1,
            Governments = 4,
            TenantId = tenantId
        };
        var handler = new SeedCustomersCommandHandler(context);

        Result<SeedCustomersResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.TenantId.ShouldBe(tenantId);

        result.Value.Generated.Persons.ShouldBe(2);
        result.Value.Generated.Companies.ShouldBe(3);
        result.Value.Generated.Schools.ShouldBe(1);
        result.Value.Generated.Governments.ShouldBe(4);
        result.Value.Generated.Total.ShouldBe(10);

        result.Value.TotalsInDatabase.Persons.ShouldBe(2);
        result.Value.TotalsInDatabase.Companies.ShouldBe(3);
        result.Value.TotalsInDatabase.Schools.ShouldBe(1);
        result.Value.TotalsInDatabase.Governments.ShouldBe(4);
        result.Value.TotalsInDatabase.Total.ShouldBe(10);

        (await context.Persons.CountAsync(p => p.TenantId == tenantId)).ShouldBe(2);
        (await context.Companies.CountAsync()).ShouldBe(3);
    }

    [Fact]
    public async Task Handle_Should_UseGeneratedTenant_WhenTenantIdOmitted()
    {
        await using TestDbContext context = CreateDbContext();
        var command = new SeedCustomersCommand { Persons = 1 };
        var handler = new SeedCustomersCommandHandler(context);

        Result<SeedCustomersResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.TenantId.ShouldNotBe(Guid.Empty);
        (await context.Persons.CountAsync(p => p.TenantId == result.Value.TenantId)).ShouldBe(1);
    }
}
