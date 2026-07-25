using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Governments.Get;

internal sealed class GetGovernmentsQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetGovernmentsQuery, List<GovernmentResponse>>
{
    public async Task<Result<List<GovernmentResponse>>> Handle(
        GetGovernmentsQuery query,
        CancellationToken cancellationToken)
    {
        List<GovernmentResponse>? governments = await cache.GetOrCreateListAsync(
            query.TenantId,
            CustomerType.Government,
            async cancellation => await context.Governments
                .Where(g => g.TenantId == query.TenantId)
                .Select(g => new GovernmentResponse
                {
                    Id = g.Id,
                    TenantId = g.TenantId,
                    Status = g.Status,
                    Created = g.Created,
                    Modified = g.Modified,
                    Name = g.Name,
                    Country = g.Country,
                    Department = g.Department,
                    City = g.City,
                    Region = g.Region,
                    EstablishedYear = g.EstablishedYear,
                    JurisdictionLevel = g.JurisdictionLevel,
                    Website = g.Website
                })
                .ToListAsync(cancellation),
            cancellationToken: cancellationToken);

        return governments ?? [];
    }
}
