using SharedKernel;

namespace Domain.Customers;

public sealed record CustomerCreatedDomainEvent(Guid CustomerId) : IDomainEvent;
