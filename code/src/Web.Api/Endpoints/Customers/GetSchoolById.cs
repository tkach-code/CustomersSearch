using Application.Abstractions.Messaging;
using Application.Customers.Schools.GetById;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetSchoolById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/schools/{id:guid}", async (
            Guid id,
            Guid tenantId,
            IQueryHandler<GetSchoolByIdQuery, SchoolResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetSchoolByIdQuery(id, tenantId);

            Result<SchoolResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
