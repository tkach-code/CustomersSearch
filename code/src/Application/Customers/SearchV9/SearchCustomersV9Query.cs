using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV9;

public sealed record SearchCustomersV9Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
