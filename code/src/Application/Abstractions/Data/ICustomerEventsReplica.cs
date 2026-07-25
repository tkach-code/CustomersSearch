using Domain.Customers;

namespace Application.Abstractions.Data;

public interface ICustomerEventsReplica
{
    Task<IReadOnlyList<CustomerEventsReplicaSearchResult>> SearchAsync(
        Guid tenantId,
        string searchPattern,
        CancellationToken cancellationToken = default);
    Task<int?> CountAsync(CancellationToken cancellationToken = default);
}

public sealed class CustomerEventsReplicaSearchResult
{
    public CustomerType Type { get; set; }
    public Guid CustomerId { get; set; }
    public string Name { get; set; }
    public string TradingName { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid TenantId { get; set; }
}
