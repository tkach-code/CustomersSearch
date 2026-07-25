using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Schools.Get;

internal sealed class GetSchoolsQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetSchoolsQuery, List<SchoolResponse>>
{
    public async Task<Result<List<SchoolResponse>>> Handle(
        GetSchoolsQuery query,
        CancellationToken cancellationToken)
    {
        List<SchoolResponse>? schools = await cache.GetOrCreateListAsync(
            query.TenantId,
            CustomerType.School,
            async cancellation => await context.Schools
                .Where(e => e.TenantId == query.TenantId)
                .Select(e => new SchoolResponse
                {
                    Id = e.Id,
                    TenantId = e.TenantId,
                    Status = e.Status,
                    Created = e.Created,
                    Modified = e.Modified,
                    Name = e.Name,
                    StudentsNumber = e.StudentsNumber,
                    Country = e.Country,
                    City = e.City,
                    FoundedYear = e.FoundedYear,
                    AccreditationStatus = e.AccreditationStatus,
                    Website = e.Website
                })
                .ToListAsync(cancellation),
            cancellationToken: cancellationToken);

        return schools ?? [];
    }
}
