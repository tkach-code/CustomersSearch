using Microsoft.Extensions.Hosting;
using SharedKernel;

namespace Web.Api.Endpoints.Root;

internal sealed class GetInfo : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/", (IHostEnvironment environment, IDateTimeProvider dateTimeProvider) =>
        {
            var response = new AppInfoResponse
            {
                AppName = environment.ApplicationName,
                ServerName = Environment.MachineName,
                ResponseDateTimeUtc = dateTimeProvider.UtcNow
            };

            return Results.Ok(response);
        })
        .WithTags(Tags.System);
    }
}

internal sealed class AppInfoResponse
{
    public required string AppName { get; init; }

    public required string ServerName { get; init; }

    public required DateTime ResponseDateTimeUtc { get; init; }
}
