using Application.Abstractions.Messaging;

namespace Application.Customers.Persons.Get;

public sealed record GetPersonsQuery(Guid TenantId) : IQuery<List<PersonResponse>>;
