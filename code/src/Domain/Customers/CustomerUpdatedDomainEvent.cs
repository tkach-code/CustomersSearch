using SharedKernel;

namespace Domain.Customers;

public sealed record CustomerUpdatedDomainEvent(Guid CustomerId) : IDomainEvent;
