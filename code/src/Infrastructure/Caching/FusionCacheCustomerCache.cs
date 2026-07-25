using Application.Abstractions.Caching;
using Domain.Customers;
using ZiggyCreatures.Caching.Fusion;

namespace Infrastructure.Caching;

internal sealed class FusionCacheCustomerCache(IFusionCache cache) : ICustomerCache
{
    public Task<T?> GetOrCreateByIdAsync<T>(
        Guid tenantId,
        CustomerType type,
        Guid customerId,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken = default) where T : class
    {
        return GetOrSetAsync(ByIdKey(type, tenantId, customerId), Tags(type, tenantId), factory, cancellationToken);
    }

    public Task<T?> GetOrCreateListAsync<T>(
        Guid tenantId,
        CustomerType type,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken = default) where T : class
    {
        return GetOrSetAsync(ListKey(type, tenantId), Tags(type, tenantId), factory, cancellationToken);
    }

    public Task<T?> GetOrCreateSearchAsync<T>(
        Guid tenantId,
        string searchTerm,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken = default) where T : class
    {
        return GetOrSetAsync(SearchKey(tenantId, searchTerm), [TenantTag(tenantId)], factory, cancellationToken);
    }

    public async Task InvalidateCustomerAsync(
        Guid tenantId,
        CustomerType type,
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        await cache.RemoveAsync(ByIdKey(type, tenantId, customerId), token: cancellationToken);
        await cache.RemoveByTagAsync(TenantTag(tenantId), token: cancellationToken);
    }

    private async Task<T?> GetOrSetAsync<T>(
        string key,
        IEnumerable<string> tags,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken) where T : class
    {
        return await cache.GetOrSetAsync<T?>(
            key,
            async (_, token) => await factory(token),
            tags: tags,
            token: cancellationToken);
    }

    private static string ByIdKey(CustomerType type, Guid tenantId, Guid customerId) =>
        $"customers:{type}:{tenantId}:{customerId}";

    private static string ListKey(CustomerType type, Guid tenantId) => $"customers:list:{type}:{tenantId}";

#pragma warning disable CA1308
    private static string SearchKey(Guid tenantId, string searchTerm) =>
        $"customers:search:{tenantId}:{searchTerm.Trim().ToLowerInvariant()}";
#pragma warning restore CA1308

    private static string TypeTag(CustomerType type, Guid tenantId) => $"customers:{type}:{tenantId}";

    private static string TenantTag(Guid tenantId) => $"customers:{tenantId}";

    private static string[] Tags(CustomerType type, Guid tenantId) => [TypeTag(type, tenantId), TenantTag(tenantId)];
}
