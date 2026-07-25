using Application.Abstractions.Messaging;
using Application.Customers.Schools.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Customers;

internal sealed class UpdateSchool : IEndpoint
{
    public sealed class Request
    {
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
        app.MapPut("customers/schools/{id:guid}", async (
            Guid id,
            Guid tenantId,
            Request request,
            ICommandHandler<UpdateSchoolCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateSchoolCommand
            {
                Id = id,
                TenantId = tenantId,
                Status = request.Status,
                Name = request.Name,
                StudentsNumber = request.StudentsNumber,
                Country = request.Country,
                City = request.City,
                FoundedYear = request.FoundedYear,
                AccreditationStatus = request.AccreditationStatus,
                Website = request.Website
            };

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Customers)
        .RequireAuthorization();
    }
}
