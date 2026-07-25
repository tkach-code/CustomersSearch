using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Governments.GetById;

internal sealed class GetGovernmentByIdQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetGovernmentByIdQuery, GovernmentResponse>
{
    public async Task<Result<GovernmentResponse>> Handle(
        GetGovernmentByIdQuery query,
        CancellationToken cancellationToken)
    {
        GovernmentResponse? government = await cache.GetOrCreateByIdAsync(
            query.TenantId,
            CustomerType.Government,
            query.Id,
            async cancellation => await context.Governments
                .Where(g => g.Id == query.Id && g.TenantId == query.TenantId)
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
                .SingleOrDefaultAsync(cancellation),
            cancellationToken: cancellationToken);

        if (government is null)
        {
            return Result.Failure<GovernmentResponse>(CustomerErrors.NotFound(query.Id));
        }

        return government;
    }
}
