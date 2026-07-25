using Application.Abstractions.Data;
using Application.Customers.SearchV9;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SearchCustomersV9QueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnSearchTermRequired_WhenSearchTermIsEmpty()
    {
        ICustomerEventsReplica replica = Substitute.For<ICustomerEventsReplica>();
        var query = new SearchCustomersV9Query(Guid.NewGuid(), string.Empty);
        var handler = new SearchCustomersV9QueryHandler(replica);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.SearchTermRequired());
        await replica.DidNotReceive().SearchAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_MapReplicaResultsIntoResponse_WhenSearchTermIsProvided()
    {
        var tenantId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        ICustomerEventsReplica replica = Substitute.For<ICustomerEventsReplica>();
        replica.SearchAsync(tenantId, "%Integration%", Arg.Any<CancellationToken>())
            .Returns(new List<CustomerEventsReplicaSearchResult>
            {
                new()
                {
                    Type = CustomerType.Person,
                    CustomerId = customerId,
                    Name = "Integration Tester",
                    TradingName = string.Empty,
                    CreatedDate = createdDate,
                    TenantId = tenantId
                }
            });

        var handler = new SearchCustomersV9QueryHandler(replica);

        Result<CustomerSearchResponse> result =
            await handler.Handle(new SearchCustomersV9Query(tenantId, "Integration"), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
        result.Value.Result.ShouldContain(r => r.CustomerId == customerId && r.Name == "Integration Tester");
    }
}
