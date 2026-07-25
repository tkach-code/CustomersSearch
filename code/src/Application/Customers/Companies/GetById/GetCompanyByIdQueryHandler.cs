using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Companies.GetById;

internal sealed class GetCompanyByIdQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetCompanyByIdQuery, CompanyResponse>
{
    public async Task<Result<CompanyResponse>> Handle(GetCompanyByIdQuery query, CancellationToken cancellationToken)
    {
        CompanyResponse? company = await cache.GetOrCreateByIdAsync(
            query.TenantId,
            CustomerType.Company,
            query.Id,
            async cancellation => await context.Companies
                .Where(c => c.Id == query.Id && c.TenantId == query.TenantId)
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
                .SingleOrDefaultAsync(cancellation),
            cancellationToken: cancellationToken);

        if (company is null)
        {
            return Result.Failure<CompanyResponse>(CustomerErrors.NotFound(query.Id));
        }

        return company;
    }
}
