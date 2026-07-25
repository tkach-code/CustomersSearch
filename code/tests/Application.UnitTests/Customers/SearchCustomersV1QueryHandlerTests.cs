using Application.Customers.SearchV1;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SearchCustomersV1QueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnSearchTermRequired_WhenSearchTermIsEmpty()
    {
        await using TestDbContext context = CreateDbContext();
        var query = new SearchCustomersV1Query(Guid.NewGuid(), string.Empty);
        var handler = new SearchCustomersV1QueryHandler(context);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.SearchTermRequired());
    }
}
