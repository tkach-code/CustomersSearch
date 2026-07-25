using Application.Abstractions.Messaging;

namespace Application.Customers.Schools.Get;

public sealed record GetSchoolsQuery(Guid TenantId) : IQuery<List<SchoolResponse>>;
