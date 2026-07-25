using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Schools.Update;

internal sealed class UpdateSchoolCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<UpdateSchoolCommand>
{
    public async Task<Result> Handle(UpdateSchoolCommand command, CancellationToken cancellationToken)
    {
        School? school = await context.Schools
            .SingleOrDefaultAsync(e => e.Id == command.Id && e.TenantId == command.TenantId, cancellationToken);

        if (school is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        school.Status = command.Status;
        school.Name = command.Name;
        school.StudentsNumber = command.StudentsNumber;
        school.Country = command.Country;
        school.City = command.City;
        school.FoundedYear = command.FoundedYear;
        school.AccreditationStatus = command.AccreditationStatus;
        school.Website = command.Website;
        school.Modified = dateTimeProvider.UtcNow;

        school.Raise(new CustomerUpdatedDomainEvent(school.Id));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
