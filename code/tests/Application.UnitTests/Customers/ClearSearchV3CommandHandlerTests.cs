using Application.Abstractions.Data;
using Application.Customers.ClearSearchV3;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class ClearSearchV3CommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnDeletedRowCount_WhenSnapshotCleared()
    {
        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        readModel.ClearAsync(Arg.Any<CancellationToken>()).Returns(42);

        var handler = new ClearSearchV3CommandHandler(readModel);

        Result<ClearSearchV3Response> result =
            await handler.Handle(new ClearSearchV3Command(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Deleted.ShouldBe(42);
        await readModel.Received(1).ClearAsync(Arg.Any<CancellationToken>());
    }
}
