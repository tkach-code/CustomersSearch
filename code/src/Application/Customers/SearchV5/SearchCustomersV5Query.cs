using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV5;

public sealed record SearchCustomersV5Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
