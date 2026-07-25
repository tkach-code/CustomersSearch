using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using SharedKernel;

namespace Application.Customers.Governments.Create;

internal sealed class CreateGovernmentCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<CreateGovernmentCommand, CreateGovernmentResponse>
{
    public async Task<Result<CreateGovernmentResponse>> Handle(
        CreateGovernmentCommand command,
        CancellationToken cancellationToken)
    {
        var government = new Government
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            Status = command.Status,
            Created = dateTimeProvider.UtcNow,
            Type = CustomerType.Government,
            Name = command.Name,
            Country = command.Country,
            Department = command.Department,
            City = command.City,
            Region = command.Region,
            EstablishedYear = command.EstablishedYear,
            JurisdictionLevel = command.JurisdictionLevel,
            Website = command.Website
        };

        government.Raise(new CustomerCreatedDomainEvent(government.Id));

        context.Governments.Add(government);

        await context.SaveChangesAsync(cancellationToken);

        return new CreateGovernmentResponse(government.Id);
    }
}
