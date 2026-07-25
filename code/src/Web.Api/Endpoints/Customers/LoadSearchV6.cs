using Application.Abstractions.Messaging;
using Application.Customers.LoadSearchV6;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class LoadSearchV6 : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/search-v6/load", async (
            ICommandHandler<LoadSearchV6Command, LoadSearchV6Response> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new LoadSearchV6Command();

            Result<LoadSearchV6Response> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
