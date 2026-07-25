using Application.Abstractions.Messaging;
using Application.Customers.Schools.Get;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class GetSchools : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("customers/schools", async (
            Guid tenantId,
            IQueryHandler<GetSchoolsQuery, List<SchoolResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetSchoolsQuery(tenantId);

            Result<List<SchoolResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
