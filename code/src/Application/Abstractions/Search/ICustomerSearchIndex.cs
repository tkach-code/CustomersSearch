using Domain.Customers;

namespace Application.Abstractions.Search;

public interface ICustomerSearchIndex
{
    Task<IReadOnlyList<CustomerSearchIndexResult>> SearchAsync(
        Guid tenantId,
        string searchTerm,
        CancellationToken cancellationToken = default);
    Task<int> IndexAllAsync(CancellationToken cancellationToken = default);
    Task<int> ClearAsync(CancellationToken cancellationToken = default);
    Task IndexCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task DeleteCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}

public sealed record CustomerSearchIndexResult(
    CustomerType Type,
    Guid CustomerId,
    string Name,
    string TradingName,
    DateTime CreatedDate,
    Guid TenantId);
