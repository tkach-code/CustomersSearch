using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Web.Api.Extensions;

public static class StartupReadinessExtensions
{
    public static WebApplication UseStartupReadinessLog(this WebApplication app)
    {
        app.Lifetime.ApplicationStarted.Register(() =>
        {
            ILogger logger = app.Services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("Web.Api.Startup");

            HealthReport report = app.Services
                .GetRequiredService<HealthCheckService>()
                .CheckHealthAsync()
                .GetAwaiter()
                .GetResult();

            string addresses = app.Urls.Count > 0 ? string.Join(", ", app.Urls) : "(host-configured)";

            if (report.Status == HealthStatus.Healthy)
            {
                logger.LogInformation(
                    "Web.Api is READY — all systems up and running. Health: {HealthStatus}. Listening on: {Addresses}",
                    report.Status,
                    addresses);

                WriteBanner(
                    $"Web.Api is READY - all systems up and running.\nHealth: {report.Status}   Listening on: {addresses}",
                    ConsoleColor.Green);
            }
            else
            {
                string unhealthy = string.Join(
                    ", ",
                    report.Entries
                        .Where(entry => entry.Value.Status != HealthStatus.Healthy)
                        .Select(entry => $"{entry.Key}={entry.Value.Status}"));

                logger.LogWarning(
                    "Web.Api started but is NOT fully healthy. Health: {HealthStatus}. Listening on: {Addresses}. Degraded/unhealthy checks: {UnhealthyChecks}",
                    report.Status,
                    addresses,
                    unhealthy);

                WriteBanner(
                    $"Web.Api started but is NOT fully healthy.\nHealth: {report.Status}   Listening on: {addresses}\nDegraded/unhealthy checks: {unhealthy}",
                    ConsoleColor.Yellow);
            }
        });

        return app;
    }

    private static void WriteBanner(string message, ConsoleColor color)
    {
        string[] lines = message.Split('\n');
        int width = Math.Max(lines.Max(line => line.Length), 40) + 2;
        string border = new('═', width);

        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color;

        Console.WriteLine();
        Console.WriteLine($"╔{border}╗");
        foreach (string line in lines)
        {
            Console.WriteLine($"║ {line.PadRight(width - 2)} ║");
        }
        Console.WriteLine($"╚{border}╝");
        Console.WriteLine();

        Console.ForegroundColor = previous;
    }
}
