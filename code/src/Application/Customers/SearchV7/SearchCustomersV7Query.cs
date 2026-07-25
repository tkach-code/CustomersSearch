using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV7;

public sealed record SearchCustomersV7Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
