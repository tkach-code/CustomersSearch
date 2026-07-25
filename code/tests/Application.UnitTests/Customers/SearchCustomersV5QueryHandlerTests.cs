using Application.Customers.SearchV5;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SearchCustomersV5QueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnSearchTermRequired_WhenSearchTermIsEmpty()
    {
        await using TestDbContext context = CreateDbContext();
        var query = new SearchCustomersV5Query(Guid.NewGuid(), string.Empty);
        var handler = new SearchCustomersV5QueryHandler(context);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.SearchTermRequired());
    }

    [Fact]
    public async Task Handle_Should_ReturnEmptyResult_WhenSearchTermIsOnlyOperatorCharacters()
    {
        await using TestDbContext context = CreateDbContext();
        var query = new SearchCustomersV5Query(Guid.NewGuid(), "&|!():*");
        var handler = new SearchCustomersV5QueryHandler(context);

        Result<CustomerSearchResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Result.ShouldBeEmpty();
        result.Value.Count.ShouldBe(0);
    }
}
