using Application.Abstractions.Messaging;

namespace Application.Customers.Persons.Delete;

public sealed record DeletePersonCommand(Guid Id, Guid TenantId) : ICommand;
