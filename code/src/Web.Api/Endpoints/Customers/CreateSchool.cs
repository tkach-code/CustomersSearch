using Application.Abstractions.Messaging;
using Application.Customers.Schools.Create;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class CreateSchool : IEndpoint
{
    public sealed class Request
    {
        public Guid TenantId { get; set; }
        public string Status { get; set; }
        public string Name { get; set; }
        public int StudentsNumber { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public int FoundedYear { get; set; }
        public string AccreditationStatus { get; set; }
        public string? Website { get; set; }
    }

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("customers/schools", async (
            Request request,
            ICommandHandler<CreateSchoolCommand, CreateSchoolResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new CreateSchoolCommand
            {
                TenantId = request.TenantId,
                Status = request.Status,
                Name = request.Name,
                StudentsNumber = request.StudentsNumber,
                Country = request.Country,
                City = request.City,
                FoundedYear = request.FoundedYear,
                AccreditationStatus = request.AccreditationStatus,
                Website = request.Website
            };

            Result<CreateSchoolResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
