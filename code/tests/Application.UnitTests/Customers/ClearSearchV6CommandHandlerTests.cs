using Application.Abstractions.Search;
using Application.Customers.ClearSearchV6;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class ClearSearchV6CommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnDeletedRowCount_WhenIndexCleared()
    {
        ICustomerSearchIndex index = Substitute.For<ICustomerSearchIndex>();
        index.ClearAsync(Arg.Any<CancellationToken>()).Returns(42);

        var handler = new ClearSearchV6CommandHandler(index);

        Result<ClearSearchV6Response> result =
            await handler.Handle(new ClearSearchV6Command(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Deleted.ShouldBe(42);
        await index.Received(1).ClearAsync(Arg.Any<CancellationToken>());
    }
}
