using Application.Abstractions.Messaging;
using Application.Customers.SearchV3;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class SearchV3 : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/search-v3", async (
            Guid tenantId,
            string searchTerm,
            IQueryHandler<SearchCustomersV3Query, CustomerSearchResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new SearchCustomersV3Query(tenantId, searchTerm);

            Result<CustomerSearchResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
