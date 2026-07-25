using Application.Abstractions.Messaging;

namespace Application.Customers.Schools.GetById;

public sealed record GetSchoolByIdQuery(Guid Id, Guid TenantId) : IQuery<SchoolResponse>;
