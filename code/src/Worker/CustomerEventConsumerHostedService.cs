using Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Worker;

internal sealed class CustomerEventConsumerHostedService(
    CustomerEventConsumer consumer,
    IConfiguration configuration,
    ILogger<CustomerEventConsumerHostedService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int retryDelaySeconds = configuration.GetValue("RabbitMq:ConsumerStartRetryDelaySeconds", 5);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await consumer.StartConsumingAsync(stoppingToken);
                return;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(
                    ex,
                    "Failed to connect to RabbitMQ and start consuming customer sync events; retrying in {DelaySeconds}s",
                    retryDelaySeconds);

                await Task.Delay(TimeSpan.FromSeconds(retryDelaySeconds), stoppingToken);
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await consumer.StopConsumingAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }
}
