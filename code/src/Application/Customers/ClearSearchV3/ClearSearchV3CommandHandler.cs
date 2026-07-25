using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using SharedKernel;

namespace Application.Customers.ClearSearchV3;

internal sealed class ClearSearchV3CommandHandler(ICustomerSearchReadModel readModel)
    : ICommandHandler<ClearSearchV3Command, ClearSearchV3Response>
{
    public async Task<Result<ClearSearchV3Response>> Handle(
        ClearSearchV3Command command,
        CancellationToken cancellationToken)
    {
        int deleted = await readModel.ClearAsync(cancellationToken);

        return new ClearSearchV3Response(deleted);
    }
}
