using Application.Abstractions.Messaging;
using Application.Customers.LoadSearchV3;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class LoadSearchV3 : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/search-v3/load", async (
            ICommandHandler<LoadSearchV3Command, LoadSearchV3Response> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new LoadSearchV3Command();

            Result<LoadSearchV3Response> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
