using Application.Abstractions.Messaging;
using Application.Customers.Persons.Create;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class CreatePerson : IEndpoint
{
    public sealed class Request
    {
        public Guid TenantId { get; set; }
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
        app.MapPost("customers/persons", async (
            Request request,
            ICommandHandler<CreatePersonCommand, CreatePersonResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreatePersonCommand
            {
                TenantId = request.TenantId,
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

            Result<CreatePersonResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
