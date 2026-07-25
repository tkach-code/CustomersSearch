using Application.Abstractions.Messaging;

namespace Application.Customers.Schools.Delete;

public sealed record DeleteSchoolCommand(Guid Id, Guid TenantId) : ICommand;
