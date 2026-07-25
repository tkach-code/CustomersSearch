using Application.Abstractions.Search;
using Application.Customers.SearchV6;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SearchCustomersV6QueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnSearchTermRequired_WhenSearchTermIsEmpty()
    {
        ICustomerSearchIndex index = Substitute.For<ICustomerSearchIndex>();
        var query = new SearchCustomersV6Query(Guid.NewGuid(), string.Empty);
        var handler = new SearchCustomersV6QueryHandler(index);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.SearchTermRequired());
        await index.DidNotReceive().SearchAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_MapIndexResultsIntoResponse_WhenSearchTermIsProvided()
    {
        var tenantId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var createdDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        ICustomerSearchIndex index = Substitute.For<ICustomerSearchIndex>();
        index.SearchAsync(tenantId, "Integration", Arg.Any<CancellationToken>())
            .Returns(new List<CustomerSearchIndexResult>
            {
                new(CustomerType.Person, customerId, "Integration Tester", string.Empty, createdDate, tenantId)
            });

        var handler = new SearchCustomersV6QueryHandler(index);

        Result<CustomerSearchResponse> result =
            await handler.Handle(new SearchCustomersV6Query(tenantId, "Integration"), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Count.ShouldBe(1);
        result.Value.Result.ShouldContain(r => r.CustomerId == customerId && r.Name == "Integration Tester");
    }
}
