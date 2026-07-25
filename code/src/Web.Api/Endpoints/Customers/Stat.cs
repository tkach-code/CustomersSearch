using Application.Abstractions.Messaging;
using Application.Customers.Stat;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class Stat : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/stat", async (
            IQueryHandler<GetCustomerStatQuery, CustomerStatResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetCustomerStatQuery();

            Result<CustomerStatResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
