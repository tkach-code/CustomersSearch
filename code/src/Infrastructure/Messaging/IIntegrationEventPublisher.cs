using Infrastructure.Outbox;

namespace Infrastructure.Messaging;

internal interface IIntegrationEventPublisher
{
    Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken = default);
}
