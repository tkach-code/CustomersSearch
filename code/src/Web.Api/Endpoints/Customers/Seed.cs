using Application.Abstractions.Messaging;
using Application.Customers.Seed;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class Seed : IEndpoint
{
    public sealed class Request
    {
        public int Persons { get; set; }
        public int Companies { get; set; }
        public int Schools { get; set; }
        public int Governments { get; set; }
        public Guid? TenantId { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/seed", async (
            Request request,
            ICommandHandler<SeedCustomersCommand, SeedCustomersResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new SeedCustomersCommand
            {
                Persons = request.Persons,
                Companies = request.Companies,
                Schools = request.Schools,
                Governments = request.Governments,
                TenantId = request.TenantId
            };

            Result<SeedCustomersResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
