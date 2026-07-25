using Application.Abstractions.Messaging;
using Application.Customers.Companies.Delete;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class DeleteCompany : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("customers/companies/{id:guid}", async (
            Guid id,
            Guid tenantId,
            ICommandHandler<DeleteCompanyCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteCompanyCommand(id, tenantId);

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
