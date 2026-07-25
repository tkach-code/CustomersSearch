using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Companies.Update;

internal sealed class UpdateCompanyCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<UpdateCompanyCommand>
{
    public async Task<Result> Handle(UpdateCompanyCommand command, CancellationToken cancellationToken)
    {
        Company? company = await context.Companies
            .SingleOrDefaultAsync(c => c.Id == command.Id && c.TenantId == command.TenantId, cancellationToken);

        if (company is null)
        {
            return Result.Failure(CustomerErrors.NotFound(command.Id));
        }

        company.Status = command.Status;
        company.RegisteredName = command.RegisteredName;
        company.TradingName = command.TradingName;
        company.AnnualRevenue = command.AnnualRevenue;
        company.RegistrationNumber = command.RegistrationNumber;
        company.CountryOfRegistration = command.CountryOfRegistration;
        company.Email = command.Email;
        company.Telephone = command.Telephone;
        company.Modified = dateTimeProvider.UtcNow;

        company.Raise(new CustomerUpdatedDomainEvent(company.Id));

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
