using Application.Abstractions.Caching;
using Application.Customers.Governments.Get;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetGovernmentsQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnOnlyGovernmentsForTenant()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();

        context.Governments.Add(new Government
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Government,
            Name = "Test Department",
            Country = "GBR",
            Department = "Testing",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 1950,
            JurisdictionLevel = "National"
        });
        context.Governments.Add(new Government
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Government,
            Name = "Other Department",
            Country = "USA",
            Department = "Other",
            City = "Boston",
            Region = "Massachusetts",
            EstablishedYear = 1980,
            JurisdictionLevel = "State"
        });
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<List<GovernmentResponse>>();
        var handler = new GetGovernmentsQueryHandler(context, cache);
        var query = new GetGovernmentsQuery(tenantId);

        Result<List<GovernmentResponse>> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
        result.Value.Single().Name.ShouldBe("Test Department");
    }
}
