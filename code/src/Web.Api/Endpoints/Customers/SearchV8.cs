using Application.Abstractions.Messaging;
using Application.Customers.SearchV8;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class SearchV8 : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/search-v8", async (
            Guid tenantId,
            string searchTerm,
            IQueryHandler<SearchCustomersV8Query, CustomerSearchResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new SearchCustomersV8Query(tenantId, searchTerm);

            Result<CustomerSearchResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
