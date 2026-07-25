using Application.Abstractions.Messaging;
using Application.Customers.Companies.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetCompanies : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/companies", async (
            Guid tenantId,
            IQueryHandler<GetCompaniesQuery, List<CompanyResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetCompaniesQuery(tenantId);

            Result<List<CompanyResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
