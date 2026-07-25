using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Persons.Get;

internal sealed class GetPersonsQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetPersonsQuery, List<PersonResponse>>
{
    public async Task<Result<List<PersonResponse>>> Handle(GetPersonsQuery query, CancellationToken cancellationToken)
    {
        List<PersonResponse>? persons = await cache.GetOrCreateListAsync(
            query.TenantId,
            CustomerType.Person,
            async cancellation => await context.Persons
                .Where(p => p.TenantId == query.TenantId)
                .Select(p => new PersonResponse
                {
                    Id = p.Id,
                    TenantId = p.TenantId,
                    Status = p.Status,
                    Created = p.Created,
                    Modified = p.Modified,
                    FirstName = p.FirstName,
                    MiddleName = p.MiddleName,
                    LastName = p.LastName,
                    DateOfBirth = p.DateOfBirth,
                    CountryOfResidence = p.CountryOfResidence,
                    EmailAddress = p.EmailAddress,
                    Telephone = p.Telephone,
                    NationalIdentificationNumber = p.NationalIdentificationNumber
                })
                .ToListAsync(cancellation),
            cancellationToken: cancellationToken);

        return persons ?? [];
    }
}
