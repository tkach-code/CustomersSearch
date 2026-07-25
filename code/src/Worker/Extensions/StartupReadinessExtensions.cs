using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Worker.Extensions;

public static class StartupReadinessExtensions
{
    private const string BackgroundServices = "OutboxRelay, CustomerEventConsumer, CustomerSearchFullSync";
    public static WebApplication UseStartupReadinessLog(this WebApplication app)
    {
        app.Lifetime.ApplicationStarted.Register(() =>
        {
            ILogger logger = app.Services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("Worker.Startup");

            HealthReport report = app.Services
                .GetRequiredService<HealthCheckService>()
                .CheckHealthAsync()
                .GetAwaiter()
                .GetResult();

            string addresses = app.Urls.Count > 0 ? string.Join(", ", app.Urls) : "(host-configured)";

            if (report.Status == HealthStatus.Healthy)
            {
                logger.LogInformation(
                    "Worker is READY — all systems up and running. Health: {HealthStatus}. Listening on: {Addresses}. Background services: {BackgroundServices}",
                    report.Status,
                    addresses,
                    BackgroundServices);

                WriteBanner(
                    $"Worker is READY - all systems up and running.\nHealth: {report.Status}   Listening on: {addresses}\nBackground services: {BackgroundServices}",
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
                    "Worker started but is NOT fully healthy. Health: {HealthStatus}. Listening on: {Addresses}. Background services: {BackgroundServices}. Degraded/unhealthy checks: {UnhealthyChecks}",
                    report.Status,
                    addresses,
                    BackgroundServices,
                    unhealthy);

                WriteBanner(
                    $"Worker started but is NOT fully healthy.\nHealth: {report.Status}   Listening on: {addresses}\nBackground services: {BackgroundServices}\nDegraded/unhealthy checks: {unhealthy}",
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
