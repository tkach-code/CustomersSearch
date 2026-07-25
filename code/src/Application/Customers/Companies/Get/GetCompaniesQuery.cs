using Application.Abstractions.Messaging;

namespace Application.Customers.Companies.Get;

public sealed record GetCompaniesQuery(Guid TenantId) : IQuery<List<CompanyResponse>>;
