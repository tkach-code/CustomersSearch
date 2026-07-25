using Domain.Customers;

namespace Application.Abstractions.Caching;

public interface ICustomerCache
{
    Task<T?> GetOrCreateByIdAsync<T>(
        Guid tenantId,
        CustomerType type,
        Guid customerId,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken = default) where T : class;

    Task<T?> GetOrCreateListAsync<T>(
        Guid tenantId,
        CustomerType type,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken = default) where T : class;

    Task<T?> GetOrCreateSearchAsync<T>(
        Guid tenantId,
        string searchTerm,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken = default) where T : class;

    Task InvalidateCustomerAsync(
        Guid tenantId,
        CustomerType type,
        Guid customerId,
        CancellationToken cancellationToken = default);
}
