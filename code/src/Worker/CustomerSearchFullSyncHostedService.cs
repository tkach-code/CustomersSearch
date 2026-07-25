using System.Diagnostics;
using Application.Abstractions.Data;
using Application.Abstractions.Search;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Worker;

internal sealed class CustomerSearchFullSyncHostedService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<CustomerSearchFullSyncHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int fullSyncIntervalMinutes = configuration.GetValue("Search:FullSyncIntervalMinutes", 15);
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(fullSyncIntervalMinutes));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                ICustomerSearchReadModel readModel = scope.ServiceProvider.GetRequiredService<ICustomerSearchReadModel>();
                ICustomerSearchIndex searchIndex = scope.ServiceProvider.GetRequiredService<ICustomerSearchIndex>();

                var stopwatch = Stopwatch.StartNew();

                SearchSnapshotLoadResult loadResult = await readModel.LoadAsync(stoppingToken);
                await searchIndex.IndexAllAsync(stoppingToken);

                logger.LogInformation(
                    "Customer search full sync completed: {Count} customers in {ElapsedMs}ms",
                    loadResult.Total,
                    stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Customer search full sync tick failed");
            }
        }
    }
}
