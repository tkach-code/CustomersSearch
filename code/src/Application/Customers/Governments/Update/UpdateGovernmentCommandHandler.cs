using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Governments.Update;

internal sealed class UpdateGovernmentCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<UpdateGovernmentCommand>
{
    public async Task<Result> Handle(UpdateGovernmentCommand command, CancellationToken cancellationToken)
    {
        Government? government = await context.Governments
            .SingleOrDefaultAsync(g => g.Id == command.Id && g.TenantId == command.TenantId, cancellationToken);

        if (government is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        government.Status = command.Status;
        government.Name = command.Name;
        government.Country = command.Country;
        government.Department = command.Department;
        government.City = command.City;
        government.Region = command.Region;
        government.EstablishedYear = command.EstablishedYear;
        government.JurisdictionLevel = command.JurisdictionLevel;
        government.Website = command.Website;
        government.Modified = dateTimeProvider.UtcNow;

        government.Raise(new CustomerUpdatedDomainEvent(government.Id));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
