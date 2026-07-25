using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV2;

public sealed record SearchCustomersV2Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
