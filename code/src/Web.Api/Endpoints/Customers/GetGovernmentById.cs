using Application.Abstractions.Messaging;
using Application.Customers.Governments.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetGovernmentById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/governments/{id:guid}", async (
            Guid id,
            Guid tenantId,
            IQueryHandler<GetGovernmentByIdQuery, GovernmentResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetGovernmentByIdQuery(id, tenantId);

            Result<GovernmentResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
