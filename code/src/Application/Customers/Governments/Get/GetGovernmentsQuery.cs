using Application.Abstractions.Messaging;

namespace Application.Customers.Governments.Get;

public sealed record GetGovernmentsQuery(Guid TenantId) : IQuery<List<GovernmentResponse>>;
