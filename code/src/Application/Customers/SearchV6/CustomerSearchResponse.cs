using Domain.Customers;

namespace Application.Customers.SearchV6;

public sealed class CustomerSearchResponse
{
    public IEnumerable<CustomerSearchResult> Result { get; set; }
    public int Count { get; set; }
}

public sealed class CustomerSearchResult
{
    public CustomerType Type { get; set; }
    public Guid CustomerId { get; set; }
    public string Name { get; set; }
    public string TradingName { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid TenantId { get; set; }
}
