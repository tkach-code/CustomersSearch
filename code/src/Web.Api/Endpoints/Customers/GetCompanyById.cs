using Application.Abstractions.Messaging;
using Application.Customers.Companies.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetCompanyById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/companies/{id:guid}", async (
            Guid id,
            Guid tenantId,
            IQueryHandler<GetCompanyByIdQuery, CompanyResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetCompanyByIdQuery(id, tenantId);

            Result<CompanyResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
