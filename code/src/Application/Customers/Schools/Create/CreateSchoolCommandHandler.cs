using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using SharedKernel;

namespace Application.Customers.Schools.Create;

internal sealed class CreateSchoolCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<CreateSchoolCommand, CreateSchoolResponse>
{
    public async Task<Result<CreateSchoolResponse>> Handle(
        CreateSchoolCommand command,
        CancellationToken cancellationToken)
    {
        var school = new School
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            Status = command.Status,
            Created = dateTimeProvider.UtcNow,
            Type = CustomerType.School,
            Name = command.Name,
            StudentsNumber = command.StudentsNumber,
            Country = command.Country,
            City = command.City,
            FoundedYear = command.FoundedYear,
            AccreditationStatus = command.AccreditationStatus,
            Website = command.Website
        };

        school.Raise(new CustomerCreatedDomainEvent(school.Id));

        context.Schools.Add(school);

        await context.SaveChangesAsync(cancellationToken);

        return new CreateSchoolResponse(school.Id);
    }
}
