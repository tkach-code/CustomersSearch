using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using SharedKernel;

namespace Application.Customers.Persons.Create;

internal sealed class CreatePersonCommandHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    : ICommandHandler<CreatePersonCommand, CreatePersonResponse>
{
    public async Task<Result<CreatePersonResponse>> Handle(
        CreatePersonCommand command,
        CancellationToken cancellationToken)
    {
        var person = new Person
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            Status = command.Status,
            Created = dateTimeProvider.UtcNow,
            Type = CustomerType.Person,
            FirstName = command.FirstName,
            MiddleName = command.MiddleName,
            LastName = command.LastName,
            DateOfBirth = command.DateOfBirth,
            CountryOfResidence = command.CountryOfResidence,
            EmailAddress = command.EmailAddress,
            Telephone = command.Telephone,
            NationalIdentificationNumber = command.NationalIdentificationNumber
        };

        person.Raise(new CustomerCreatedDomainEvent(person.Id));

        context.Persons.Add(person);

        await context.SaveChangesAsync(cancellationToken);

        return new CreatePersonResponse(person.Id);
    }
}
