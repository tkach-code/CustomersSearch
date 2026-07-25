using Application.Abstractions.Data;
using Application.Customers.LoadSearchV3;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class LoadSearchV3CommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnLoadedRowCount_WhenSnapshotBackfilled()
    {
        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        readModel.LoadAsync(Arg.Any<CancellationToken>()).Returns(new SearchSnapshotLoadResult(5, 7));

        var handler = new LoadSearchV3CommandHandler(readModel);

        Result<LoadSearchV3Response> result =
            await handler.Handle(new LoadSearchV3Command(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Copied.ShouldBe(5);
        result.Value.Total.ShouldBe(7);
        await readModel.Received(1).LoadAsync(Arg.Any<CancellationToken>());
    }
}
