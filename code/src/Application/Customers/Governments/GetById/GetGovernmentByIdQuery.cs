using Application.Abstractions.Messaging;

namespace Application.Customers.Governments.GetById;

public sealed record GetGovernmentByIdQuery(Guid Id, Guid TenantId) : IQuery<GovernmentResponse>;
