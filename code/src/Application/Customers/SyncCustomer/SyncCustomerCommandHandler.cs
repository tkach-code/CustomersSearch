using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Search;
using SharedKernel;

namespace Application.Customers.SyncCustomer;

internal sealed class SyncCustomerCommandHandler(
    ICustomerSearchReadModel readModel,
    ICustomerSearchIndex searchIndex,
    ICustomerCache cache)
    : ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>
{
    public async Task<Result<SyncCustomerResponse>> Handle(
        SyncCustomerCommand command,
        CancellationToken cancellationToken)
    {
        if (command.EventType == CustomerSyncEventType.Deleted)
        {
            await readModel.DeleteCustomerAsync(command.CustomerId, cancellationToken);
            await searchIndex.DeleteCustomerAsync(command.CustomerId, cancellationToken);

            if (command.TenantId is not null && command.Type is not null)
            {
                await cache.InvalidateCustomerAsync(
                    command.TenantId.Value, command.Type.Value, command.CustomerId, cancellationToken);
            }

            return new SyncCustomerResponse(true);
        }

        CustomerSyncInfo? info = await readModel.UpsertCustomerAsync(command.CustomerId, cancellationToken);

        if (info is null)
        {
            return new SyncCustomerResponse(false);
        }

        await searchIndex.IndexCustomerAsync(command.CustomerId, cancellationToken);
        await cache.InvalidateCustomerAsync(info.TenantId, info.Type, command.CustomerId, cancellationToken);

        return new SyncCustomerResponse(true);
    }
}
