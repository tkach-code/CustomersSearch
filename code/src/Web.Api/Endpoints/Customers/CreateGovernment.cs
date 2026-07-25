using Application.Abstractions.Messaging;
using Application.Customers.Governments.Create;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class CreateGovernment : IEndpoint
{
    public sealed class Request
    {
        public Guid TenantId { get; set; }
        public string Status { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Department { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public int EstablishedYear { get; set; }
        public string JurisdictionLevel { get; set; }
        public string? Website { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/governments", async (
            Request request,
            ICommandHandler<CreateGovernmentCommand, CreateGovernmentResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateGovernmentCommand
            {
                TenantId = request.TenantId,
                Status = request.Status,
                Name = request.Name,
                Country = request.Country,
                Department = request.Department,
                City = request.City,
                Region = request.Region,
                EstablishedYear = request.EstablishedYear,
                JurisdictionLevel = request.JurisdictionLevel,
                Website = request.Website
            };

            Result<CreateGovernmentResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
