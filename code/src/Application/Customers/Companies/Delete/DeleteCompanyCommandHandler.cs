using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Companies.Delete;

internal sealed class DeleteCompanyCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeleteCompanyCommand>
{
    public async Task<Result> Handle(DeleteCompanyCommand command, CancellationToken cancellationToken)
    {
        Company? company = await context.Companies
            .SingleOrDefaultAsync(c => c.Id == command.Id && c.TenantId == command.TenantId, cancellationToken);

        if (company is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        context.Companies.Remove(company);

        company.Raise(new CustomerDeletedDomainEvent(company.Id, company.TenantId, company.Type));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
