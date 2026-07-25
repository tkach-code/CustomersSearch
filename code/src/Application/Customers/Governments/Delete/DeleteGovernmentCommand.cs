using Application.Abstractions.Messaging;

namespace Application.Customers.Governments.Delete;

public sealed record DeleteGovernmentCommand(Guid Id, Guid TenantId) : ICommand;
