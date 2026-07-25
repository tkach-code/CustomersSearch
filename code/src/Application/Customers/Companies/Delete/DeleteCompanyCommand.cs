using Application.Abstractions.Messaging;

namespace Application.Customers.Companies.Delete;

public sealed record DeleteCompanyCommand(Guid Id, Guid TenantId) : ICommand;
