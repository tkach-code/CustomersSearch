using Application.Customers.SearchV4;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SearchCustomersV4QueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnSearchTermRequired_WhenSearchTermIsEmpty()
    {
        await using TestDbContext context = CreateDbContext();
        var query = new SearchCustomersV4Query(Guid.NewGuid(), string.Empty);
        var handler = new SearchCustomersV4QueryHandler(context);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.SearchTermRequired());
    }
}
