using System.Text;
using System.Text.Json;
using Application.Abstractions.Messaging;
using Application.Customers.SyncCustomer;
using Domain.Customers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Infrastructure.Messaging;

internal sealed class CustomerEventConsumer(
    RabbitMqConnectionProvider connectionProvider,
    IServiceScopeFactory scopeFactory,
    ILogger<CustomerEventConsumer> logger)
{
    private IChannel? _channel;
    private string? _consumerTag;

    public async Task StartConsumingAsync(CancellationToken cancellationToken = default)
    {
        IChannel channel = await connectionProvider.GetChannelAsync(cancellationToken);

        await channel.BasicQosAsync(0, 10, false, cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += OnReceivedAsync;

        _consumerTag = await channel.BasicConsumeAsync(
            RabbitMqTopology.QueueName,
            autoAck: false,
            consumerTag: string.Empty,
            noLocal: false,
            exclusive: false,
            arguments: null,
            consumer,
            cancellationToken);

        _channel = channel;
    }

    public async Task StopConsumingAsync(CancellationToken cancellationToken = default)
    {
        if (_channel is null || _consumerTag is null)
        {
            return;
        }

        await _channel.BasicCancelAsync(_consumerTag, cancellationToken: cancellationToken);
    }

    private async Task OnReceivedAsync(object sender, BasicDeliverEventArgs ea)
    {
        IChannel channel = ((AsyncEventingBasicConsumer)sender).Channel;

        try
        {
            SyncCustomerCommand command = ToCommand(ea.RoutingKey, ea.Body.Span);

            using IServiceScope scope = scopeFactory.CreateScope();
            ICommandHandler<SyncCustomerCommand, SyncCustomerResponse> handler = scope.ServiceProvider
                .GetRequiredService<ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>>();

            await handler.Handle(command, CancellationToken.None);

            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process customers.sync message with routing key {RoutingKey}", ea.RoutingKey);
            await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false, CancellationToken.None);
        }
    }

    private static SyncCustomerCommand ToCommand(string routingKey, ReadOnlySpan<byte> body)
    {
        string json = Encoding.UTF8.GetString(body);

        return routingKey switch
        {
            "customer.created" => FromCreatedOrUpdated(json, CustomerSyncEventType.Created),
            "customer.updated" => FromCreatedOrUpdated(json, CustomerSyncEventType.Updated),
            "customer.deleted" => FromDeleted(json),
            _ => throw new InvalidOperationException($"Unknown routing key '{routingKey}'.")
        };
    }

    private static SyncCustomerCommand FromCreatedOrUpdated(string json, CustomerSyncEventType eventType)
    {
        Guid customerId = eventType == CustomerSyncEventType.Created
            ? Deserialize<CustomerCreatedDomainEvent>(json).CustomerId
            : Deserialize<CustomerUpdatedDomainEvent>(json).CustomerId;

        return new SyncCustomerCommand(customerId, eventType);
    }

    private static SyncCustomerCommand FromDeleted(string json)
    {
        CustomerDeletedDomainEvent domainEvent = Deserialize<CustomerDeletedDomainEvent>(json);

        return new SyncCustomerCommand(
            domainEvent.CustomerId, CustomerSyncEventType.Deleted, domainEvent.TenantId, domainEvent.Type);
    }

    private static T Deserialize<T>(string json) =>
        JsonSerializer.Deserialize<T>(json) ?? throw new InvalidOperationException($"Message body deserialized to null for {typeof(T).Name}.");
}
