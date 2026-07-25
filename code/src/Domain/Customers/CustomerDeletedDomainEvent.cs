using SharedKernel;

namespace Domain.Customers;

public sealed record CustomerDeletedDomainEvent(Guid CustomerId, Guid TenantId, CustomerType Type) : IDomainEvent;
