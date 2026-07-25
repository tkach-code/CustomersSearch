using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV8;

public sealed record SearchCustomersV8Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
