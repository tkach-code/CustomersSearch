using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Persons.Update;

internal sealed class UpdatePersonCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<UpdatePersonCommand>
{
    public async Task<Result> Handle(UpdatePersonCommand command, CancellationToken cancellationToken)
    {
        Person? person = await context.Persons
            .SingleOrDefaultAsync(p => p.Id == command.Id && p.TenantId == command.TenantId, cancellationToken);

        if (person is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        person.Status = command.Status;
        person.FirstName = command.FirstName;
        person.MiddleName = command.MiddleName;
        person.LastName = command.LastName;
        person.DateOfBirth = command.DateOfBirth;
        person.CountryOfResidence = command.CountryOfResidence;
        person.EmailAddress = command.EmailAddress;
        person.Telephone = command.Telephone;
        person.NationalIdentificationNumber = command.NationalIdentificationNumber;
        person.Modified = dateTimeProvider.UtcNow;

        person.Raise(new CustomerUpdatedDomainEvent(person.Id));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
