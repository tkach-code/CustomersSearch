using Infrastructure.Database;
using Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Infrastructure.Outbox;

internal sealed class OutboxProcessor(
    ApplicationDbContext dbContext,
    IIntegrationEventPublisher publisher,
    IDateTimeProvider dateTimeProvider,
    ILogger<OutboxProcessor> logger)
{
    private const int BatchSize = 50;

    public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default)
    {
        List<OutboxMessage> pending = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOnUtc == null)
            .OrderBy(message => message.OccurredOnUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (OutboxMessage message in pending)
        {
            try
            {
                await publisher.PublishAsync(message, cancellationToken);
                message.ProcessedOnUtc = dateTimeProvider.UtcNow;
            }
            catch (Exception ex)
            {
                message.Error = ex.Message;
                logger.LogError(ex, "Failed to publish outbox message {OutboxMessageId}", message.Id);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return pending.Count(message => message.ProcessedOnUtc is not null);
    }
}
