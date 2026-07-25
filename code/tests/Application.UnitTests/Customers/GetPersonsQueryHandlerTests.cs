using Application.Abstractions.Caching;
using Application.Customers.Persons.Get;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetPersonsQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnOnlyPersonsForTenant()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();

        context.Persons.Add(new Person
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Person,
            FirstName = "Ada",
            LastName = "Lovelace"
        });
        context.Persons.Add(new Person
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Person,
            FirstName = "Other",
            LastName = "Tenant"
        });
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<List<PersonResponse>>();
        var handler = new GetPersonsQueryHandler(context, cache);
        var query = new GetPersonsQuery(tenantId);

        Result<List<PersonResponse>> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
        result.Value.Single().FirstName.ShouldBe("Ada");
    }
}
