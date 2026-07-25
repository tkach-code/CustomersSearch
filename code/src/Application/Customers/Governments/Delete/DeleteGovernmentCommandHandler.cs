using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Governments.Delete;

internal sealed class DeleteGovernmentCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeleteGovernmentCommand>
{
    public async Task<Result> Handle(DeleteGovernmentCommand command, CancellationToken cancellationToken)
    {
        Government? government = await context.Governments
            .SingleOrDefaultAsync(g => g.Id == command.Id && g.TenantId == command.TenantId, cancellationToken);

        if (government is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        context.Governments.Remove(government);

        government.Raise(new CustomerDeletedDomainEvent(government.Id, government.TenantId, government.Type));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
