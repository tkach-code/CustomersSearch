using Application.Abstractions.Messaging;

namespace Application.Customers.SearchV3;

public sealed record SearchCustomersV3Query(Guid TenantId, string SearchTerm)
    : IQuery<CustomerSearchResponse>;
