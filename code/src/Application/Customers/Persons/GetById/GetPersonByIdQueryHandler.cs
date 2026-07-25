using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Persons.GetById;

internal sealed class GetPersonByIdQueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<GetPersonByIdQuery, PersonResponse>
{
    public async Task<Result<PersonResponse>> Handle(GetPersonByIdQuery query, CancellationToken cancellationToken)
    {
        PersonResponse? person = await cache.GetOrCreateByIdAsync(
            query.TenantId,
            CustomerType.Person,
            query.Id,
            async cancellation => await context.Persons
                .Where(p => p.Id == query.Id && p.TenantId == query.TenantId)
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
                .SingleOrDefaultAsync(cancellation),
            cancellationToken: cancellationToken);

        if (person is null)
        {
            return Result.Failure<PersonResponse>(CustomerErrors.NotFound(query.Id));
        }

        return person;
    }
}
