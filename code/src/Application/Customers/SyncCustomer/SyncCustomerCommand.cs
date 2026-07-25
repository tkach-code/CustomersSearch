using Application.Abstractions.Messaging;
using Domain.Customers;

namespace Application.Customers.SyncCustomer;

public sealed record SyncCustomerCommand(
    Guid CustomerId,
    CustomerSyncEventType EventType,
    Guid? TenantId = null,
    CustomerType? Type = null) : ICommand<SyncCustomerResponse>;
