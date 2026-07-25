using Application.Abstractions.Messaging;
using Application.Customers.Governments.Delete;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class DeleteGovernment : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("customers/governments/{id:guid}", async (
            Guid id,
            Guid tenantId,
            ICommandHandler<DeleteGovernmentCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteGovernmentCommand(id, tenantId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
