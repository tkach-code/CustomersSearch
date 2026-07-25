using Application.Abstractions.Messaging;

namespace Application.Customers.Persons.GetById;

public sealed record GetPersonByIdQuery(Guid Id, Guid TenantId) : IQuery<PersonResponse>;
