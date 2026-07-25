using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;
using SharedKernel;

namespace Worker.Endpoints;

internal static class RootEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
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
        });
    }
}

internal sealed class AppInfoResponse
{
    public required string AppName { get; init; }

    public required string ServerName { get; init; }

    public required DateTime ResponseDateTimeUtc { get; init; }
}
