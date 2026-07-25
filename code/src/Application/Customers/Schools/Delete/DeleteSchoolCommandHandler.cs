using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Schools.Delete;

internal sealed class DeleteSchoolCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeleteSchoolCommand>
{
    public async Task<Result> Handle(DeleteSchoolCommand command, CancellationToken cancellationToken)
    {
        School? school = await context.Schools
            .SingleOrDefaultAsync(e => e.Id == command.Id && e.TenantId == command.TenantId, cancellationToken);

        if (school is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        context.Schools.Remove(school);

        school.Raise(new CustomerDeletedDomainEvent(school.Id, school.TenantId, school.Type));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
