using Application.Abstractions.Messaging;
using Application.Customers.Persons.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetPersonById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/persons/{id:guid}", async (
            Guid id,
            Guid tenantId,
            IQueryHandler<GetPersonByIdQuery, PersonResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetPersonByIdQuery(id, tenantId);

            Result<PersonResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
