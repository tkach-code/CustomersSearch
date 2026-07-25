using Application.Abstractions.Messaging;
using Application.Abstractions.Search;
using SharedKernel;

namespace Application.Customers.ClearSearchV6;

internal sealed class ClearSearchV6CommandHandler(ICustomerSearchIndex index)
    : ICommandHandler<ClearSearchV6Command, ClearSearchV6Response>
{
    public async Task<Result<ClearSearchV6Response>> Handle(
        ClearSearchV6Command command,
        CancellationToken cancellationToken)
    {
        int deleted = await index.ClearAsync(cancellationToken);

        return new ClearSearchV6Response(deleted);
    }
}
