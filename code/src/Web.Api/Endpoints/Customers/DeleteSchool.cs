using Application.Abstractions.Messaging;
using Application.Customers.Schools.Delete;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class DeleteSchool : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("customers/schools/{id:guid}", async (
            Guid id,
            Guid tenantId,
            ICommandHandler<DeleteSchoolCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteSchoolCommand(id, tenantId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
