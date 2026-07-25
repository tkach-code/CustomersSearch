using Application.Abstractions.Messaging;
using Application.Customers.Persons.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetPersons : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/persons", async (
            Guid tenantId,
            IQueryHandler<GetPersonsQuery, List<PersonResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetPersonsQuery(tenantId);

            Result<List<PersonResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
