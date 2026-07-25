using Application.Abstractions.Messaging;
using Application.Customers.Persons.Delete;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class DeletePerson : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("customers/persons/{id:guid}", async (
            Guid id,
            Guid tenantId,
            ICommandHandler<DeletePersonCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeletePersonCommand(id, tenantId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
