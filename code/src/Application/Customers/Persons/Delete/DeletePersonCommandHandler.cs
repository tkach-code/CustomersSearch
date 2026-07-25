using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Persons.Delete;

internal sealed class DeletePersonCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeletePersonCommand>
{
    public async Task<Result> Handle(DeletePersonCommand command, CancellationToken cancellationToken)
    {
        Person? person = await context.Persons
            .SingleOrDefaultAsync(p => p.Id == command.Id && p.TenantId == command.TenantId, cancellationToken);

        if (person is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        context.Persons.Remove(person);

        person.Raise(new CustomerDeletedDomainEvent(person.Id, person.TenantId, person.Type));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
