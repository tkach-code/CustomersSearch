using Application.Abstractions.Messaging;
using Application.Customers.ClearSearchV6;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class ClearSearchV6 : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/search-v6/clear", async (
            ICommandHandler<ClearSearchV6Command, ClearSearchV6Response> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new ClearSearchV6Command();

            Result<ClearSearchV6Response> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
