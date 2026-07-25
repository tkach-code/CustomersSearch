using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV1;

public sealed record SearchCustomersV1Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
