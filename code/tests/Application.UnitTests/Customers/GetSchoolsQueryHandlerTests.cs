using Application.Abstractions.Caching;
using Application.Customers.Schools.Get;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetSchoolsQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnOnlySchoolsForTenant()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();

        context.Schools.Add(new School
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.School,
            Name = "Test University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        });
        context.Schools.Add(new School
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.School,
            Name = "Other University",
            StudentsNumber = 200,
            Country = "USA",
            City = "Boston",
            FoundedYear = 1950,
            AccreditationStatus = "Pending"
        });
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<List<SchoolResponse>>();
        var handler = new GetSchoolsQueryHandler(context, cache);
        var query = new GetSchoolsQuery(tenantId);

        Result<List<SchoolResponse>> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
        result.Value.Single().Name.ShouldBe("Test University");
    }
}
