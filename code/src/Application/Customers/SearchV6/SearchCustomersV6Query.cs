using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV6;

public sealed record SearchCustomersV6Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
