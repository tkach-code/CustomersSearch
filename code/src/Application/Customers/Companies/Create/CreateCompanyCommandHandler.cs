using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using SharedKernel;

namespace Application.Customers.Companies.Create;

internal sealed class CreateCompanyCommandHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    : ICommandHandler<CreateCompanyCommand, CreateCompanyResponse>
{
    public async Task<Result<CreateCompanyResponse>> Handle(
        CreateCompanyCommand command,
        CancellationToken cancellationToken)
    {
        var company = new Company
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            Status = command.Status,
            Created = dateTimeProvider.UtcNow,
            Type = CustomerType.Company,
            RegisteredName = command.RegisteredName,
            TradingName = command.TradingName,
            AnnualRevenue = command.AnnualRevenue,
            RegistrationNumber = command.RegistrationNumber,
            CountryOfRegistration = command.CountryOfRegistration,
            Email = command.Email,
            Telephone = command.Telephone
        };

        company.Raise(new CustomerCreatedDomainEvent(company.Id));

        context.Companies.Add(company);

        await context.SaveChangesAsync(cancellationToken);

        return new CreateCompanyResponse(company.Id);
    }
}
