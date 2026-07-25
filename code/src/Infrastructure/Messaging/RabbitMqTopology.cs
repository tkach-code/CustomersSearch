namespace Infrastructure.Messaging;

internal static class RabbitMqTopology
{
    public const string ExchangeName = "customers.events";
    public const string QueueName = "customers.sync";
    public const string DeadLetterExchangeName = "customers.sync.dlx";
    public const string DeadLetterQueueName = "customers.sync.dlx";
    public const string RoutingKeyPattern = "customer.*";
}
