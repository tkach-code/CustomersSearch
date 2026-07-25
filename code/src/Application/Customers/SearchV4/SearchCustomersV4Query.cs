using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV4;

public sealed record SearchCustomersV4Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
