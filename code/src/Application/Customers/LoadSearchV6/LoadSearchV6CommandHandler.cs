using Application.Abstractions.Messaging;
using Application.Abstractions.Search;
using SharedKernel;

namespace Application.Customers.LoadSearchV6;

internal sealed class LoadSearchV6CommandHandler(ICustomerSearchIndex index)
    : ICommandHandler<LoadSearchV6Command, LoadSearchV6Response>
{
    public async Task<Result<LoadSearchV6Response>> Handle(
        LoadSearchV6Command command,
        CancellationToken cancellationToken)
    {
        int indexed = await index.IndexAllAsync(cancellationToken);

        return new LoadSearchV6Response(indexed);
    }
}
