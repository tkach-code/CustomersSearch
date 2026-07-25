using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Companies.Get;

internal sealed class GetCompaniesQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetCompaniesQuery, List<CompanyResponse>>
{
    public async Task<Result<List<CompanyResponse>>> Handle(
        GetCompaniesQuery query,
        CancellationToken cancellationToken)
    {
        List<CompanyResponse>? companies = await cache.GetOrCreateListAsync(
            query.TenantId,
            CustomerType.Company,
            async cancellation => await context.Companies
                .Where(c => c.TenantId == query.TenantId)
                .Select(c => new CompanyResponse
                {
                    Id = c.Id,
                    TenantId = c.TenantId,
                    Status = c.Status,
                    Created = c.Created,
                    Modified = c.Modified,
                    RegisteredName = c.RegisteredName,
                    TradingName = c.TradingName,
                    AnnualRevenue = c.AnnualRevenue,
                    RegistrationNumber = c.RegistrationNumber,
                    CountryOfRegistration = c.CountryOfRegistration,
                    Email = c.Email,
                    Telephone = c.Telephone
                })
                .ToListAsync(cancellation),
            cancellationToken: cancellationToken);

        return companies ?? [];
    }
}
