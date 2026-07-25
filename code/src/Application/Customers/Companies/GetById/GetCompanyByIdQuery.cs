using Application.Abstractions.Messaging;

namespace Application.Customers.Companies.GetById;

public sealed record GetCompanyByIdQuery(Guid Id, Guid TenantId) : IQuery<CompanyResponse>;
