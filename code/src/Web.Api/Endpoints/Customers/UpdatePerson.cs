using Application.Abstractions.Messaging;
using Application.Customers.Persons.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class UpdatePerson : IEndpoint
{
    public sealed class Request
    {
        public string Status { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? CountryOfResidence { get; set; }
        public string? EmailAddress { get; set; }
        public string? Telephone { get; set; }
        public string? NationalIdentificationNumber { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("customers/persons/{id:guid}", async (
            Guid id,
            Guid tenantId,
            Request request,
            ICommandHandler<UpdatePersonCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdatePersonCommand
            {
                Id = id,
                TenantId = tenantId,
                Status = request.Status,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                CountryOfResidence = request.CountryOfResidence,
                EmailAddress = request.EmailAddress,
                Telephone = request.Telephone,
                NationalIdentificationNumber = request.NationalIdentificationNumber
            };

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
