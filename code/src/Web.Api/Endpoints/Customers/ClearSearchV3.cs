using Application.Abstractions.Messaging;
using Application.Customers.ClearSearchV3;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class ClearSearchV3 : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/search-v3/clear", async (
            ICommandHandler<ClearSearchV3Command, ClearSearchV3Response> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new ClearSearchV3Command();

            Result<ClearSearchV3Response> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
