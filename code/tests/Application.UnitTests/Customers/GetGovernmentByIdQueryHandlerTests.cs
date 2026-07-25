using Application.Abstractions.Caching;
using Application.Customers.Governments.GetById;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetGovernmentByIdQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenGovernmentDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        ICustomerCache cache = CreatePassthroughCustomerCache<GovernmentResponse>();

        var handler = new GetGovernmentByIdQueryHandler(context, cache);
        var query = new GetGovernmentByIdQuery(Guid.NewGuid(), Guid.NewGuid());

        Result<GovernmentResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(query.Id));
    }

    [Fact]
    public async Task Handle_Should_ReturnGovernment_WhenFound()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var government = new Government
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
        };
        context.Governments.Add(government);
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<GovernmentResponse>();
        var handler = new GetGovernmentByIdQueryHandler(context, cache);
        var query = new GetGovernmentByIdQuery(government.Id, tenantId);

        Result<GovernmentResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Name.ShouldBe("Test Department");
    }
}
