using Application.Abstractions.Messaging;
using Application.Customers.Companies.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class UpdateCompany : IEndpoint
{
    public sealed class Request
    {
        public string Status { get; set; }
        public string RegisteredName { get; set; }
        public string TradingName { get; set; }
        public decimal AnnualRevenue { get; set; }
        public string RegistrationNumber { get; set; }
        public string CountryOfRegistration { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("customers/companies/{id:guid}", async (
            Guid id,
            Guid tenantId,
            Request request,
            ICommandHandler<UpdateCompanyCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateCompanyCommand
            {
                Id = id,
                TenantId = tenantId,
                Status = request.Status,
                RegisteredName = request.RegisteredName,
                TradingName = request.TradingName,
                AnnualRevenue = request.AnnualRevenue,
                RegistrationNumber = request.RegistrationNumber,
                CountryOfRegistration = request.CountryOfRegistration,
                Email = request.Email,
                Telephone = request.Telephone
            };

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
