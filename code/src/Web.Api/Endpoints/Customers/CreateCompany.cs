using Application.Abstractions.Messaging;
using Application.Customers.Companies.Create;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class CreateCompany : IEndpoint
{
    public sealed class Request
    {
        public Guid TenantId { get; set; }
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
        app.MapPost("customers/companies", async (
            Request request,
            ICommandHandler<CreateCompanyCommand, CreateCompanyResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateCompanyCommand
            {
                TenantId = request.TenantId,
                Status = request.Status,
                RegisteredName = request.RegisteredName,
                TradingName = request.TradingName,
                AnnualRevenue = request.AnnualRevenue,
                RegistrationNumber = request.RegistrationNumber,
                CountryOfRegistration = request.CountryOfRegistration,
                Email = request.Email,
                Telephone = request.Telephone
            };

            Result<CreateCompanyResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
