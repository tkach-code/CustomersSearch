using Application.Abstractions.Messaging;
using Application.Customers.ReconcileSearchSnapshot;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Worker;

internal sealed class SearchSnapshotReconciliationHostedService(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<SearchSnapshotReconciliationHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int intervalSeconds = configuration.GetValue("Search:ReconciliationIntervalSeconds", 60);
        int batchSize = configuration.GetValue("Search:ReconciliationBatchSize", 200);
        
        logger.LogInformation("CustomerSearch reconciliation hosted service started with interval {IntervalSeconds} seconds and batch size {BatchSize}", intervalSeconds, batchSize);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                ICommandHandler<ReconcileSearchSnapshotCommand, ReconcileSearchSnapshotResponse> handler =
                    scope.ServiceProvider
                        .GetRequiredService<ICommandHandler<ReconcileSearchSnapshotCommand, ReconcileSearchSnapshotResponse>>();

                Result<ReconcileSearchSnapshotResponse> result = await handler.Handle(
                    new ReconcileSearchSnapshotCommand(batchSize),
                    stoppingToken);

                if (!result.IsSuccess)
                {
                    logger.LogWarning("CustomerSearch reconciliation tick failed: {Error}", result.Error);
                    continue;
                }

                ReconcileSearchSnapshotResponse response = result.Value;

                if (response.Added > 0 || response.Removed > 0)
                {
                    logger.LogInformation(
                        "CustomerSearch reconciliation: {CustomersCount} customers, {SnapshotCount} in snapshot " +
                        "before this tick — added {Added} missing, removed {Removed} orphaned",
                        response.CustomersCount,
                        response.SnapshotCount,
                        response.Added,
                        response.Removed);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "CustomerSearch reconciliation tick failed");
            }
        }
    }
}
