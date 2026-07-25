using Application.Abstractions.Messaging;
using Application.Customers.Governments.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetGovernments : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/governments", async (
            Guid tenantId,
            IQueryHandler<GetGovernmentsQuery, List<GovernmentResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetGovernmentsQuery(tenantId);

            Result<List<GovernmentResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
