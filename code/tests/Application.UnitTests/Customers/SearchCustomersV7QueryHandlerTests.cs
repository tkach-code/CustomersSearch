using Application.Abstractions.Caching;
using Application.Customers.SearchV7;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SearchCustomersV7QueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnSearchTermRequired_WhenSearchTermIsEmpty()
    {
        await using TestDbContext context = CreateDbContext();
        ICustomerCache cache = Substitute.For<ICustomerCache>();
        var query = new SearchCustomersV7Query(Guid.NewGuid(), string.Empty);
        var handler = new SearchCustomersV7QueryHandler(context, cache);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.SearchTermRequired());
        await cache.DidNotReceiveWithAnyArgs().GetOrCreateSearchAsync<CustomerSearchResponse>(
            Guid.Empty, default!, default!);
    }
}
