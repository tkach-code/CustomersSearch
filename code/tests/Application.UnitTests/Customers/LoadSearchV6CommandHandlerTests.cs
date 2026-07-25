using Application.Abstractions.Search;
using Application.Customers.LoadSearchV6;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class LoadSearchV6CommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnIndexedRowCount_WhenIndexRebuilt()
    {
        ICustomerSearchIndex index = Substitute.For<ICustomerSearchIndex>();
        index.IndexAllAsync(Arg.Any<CancellationToken>()).Returns(7);

        var handler = new LoadSearchV6CommandHandler(index);

        Result<LoadSearchV6Response> result =
            await handler.Handle(new LoadSearchV6Command(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Indexed.ShouldBe(7);
        await index.Received(1).IndexAllAsync(Arg.Any<CancellationToken>());
    }
}
