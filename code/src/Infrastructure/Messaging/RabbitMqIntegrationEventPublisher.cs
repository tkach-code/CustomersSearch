using System.Text;
using Domain.Customers;
using Infrastructure.Outbox;
using RabbitMQ.Client;

namespace Infrastructure.Messaging;

internal sealed class RabbitMqIntegrationEventPublisher(RabbitMqConnectionProvider connectionProvider)
    : IIntegrationEventPublisher
{
    public async Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        IChannel channel = await connectionProvider.GetChannelAsync(cancellationToken);

        string routingKey = GetRoutingKey(message.Type);
        byte[] body = Encoding.UTF8.GetBytes(message.Content);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json"
        };

        await channel.BasicPublishAsync(
            RabbitMqTopology.ExchangeName,
            routingKey,
            mandatory: false,
            properties,
            body,
            cancellationToken);
    }

    private static string GetRoutingKey(string outboxMessageType) => outboxMessageType switch
    {
        nameof(CustomerCreatedDomainEvent) => "customer.created",
        nameof(CustomerUpdatedDomainEvent) => "customer.updated",
        nameof(CustomerDeletedDomainEvent) => "customer.deleted",
        _ => throw new InvalidOperationException($"Unknown outbox message type '{outboxMessageType}'.")
    };
}
