using Domain.Customers;

namespace Application.Abstractions.Data;

public interface ICustomerSearchReadModel
{
    Task<int> ClearAsync(CancellationToken cancellationToken = default);
    Task<SearchSnapshotLoadResult> LoadAsync(CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<CustomerSyncInfo?> UpsertCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task DeleteCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
}

public sealed record SearchSnapshotLoadResult(int Copied, int Total);

public sealed record CustomerSyncInfo(Guid TenantId, CustomerType Type);
