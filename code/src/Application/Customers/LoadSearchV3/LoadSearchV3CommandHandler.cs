using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using SharedKernel;

namespace Application.Customers.LoadSearchV3;

internal sealed class LoadSearchV3CommandHandler(ICustomerSearchReadModel readModel)
    : ICommandHandler<LoadSearchV3Command, LoadSearchV3Response>
{
    public async Task<Result<LoadSearchV3Response>> Handle(
        LoadSearchV3Command command,
        CancellationToken cancellationToken)
    {
        SearchSnapshotLoadResult result = await readModel.LoadAsync(cancellationToken);

        return new LoadSearchV3Response(result.Copied, result.Total);
    }
}
