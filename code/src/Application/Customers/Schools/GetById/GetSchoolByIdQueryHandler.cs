using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Schools.GetById;

internal sealed class GetSchoolByIdQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetSchoolByIdQuery, SchoolResponse>
{
    public async Task<Result<SchoolResponse>> Handle(
        GetSchoolByIdQuery query,
        CancellationToken cancellationToken)
    {
        SchoolResponse? school = await cache.GetOrCreateByIdAsync(
            query.TenantId,
            CustomerType.School,
            query.Id,
            async cancellation => await context.Schools
                .Where(e => e.Id == query.Id && e.TenantId == query.TenantId)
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
                .SingleOrDefaultAsync(cancellation),
            cancellationToken: cancellationToken);

        if (school is null)
        {
            return Result.Failure<SchoolResponse>(CustomerErrors.NotFound(query.Id));
        }

        return school;
    }
}
