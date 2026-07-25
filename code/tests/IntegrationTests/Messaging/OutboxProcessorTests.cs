using System.Net.Http.Json;
using System.Text;
using Infrastructure.Database;
using Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace IntegrationTests.Messaging;

public sealed class OutboxProcessorTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CreateCompanyResponseDto(Guid Id);

    [Fact]
    public async Task ProcessPendingAsync_Should_MarkOutboxMessageProcessed_AndPublishToCustomersSyncQueue()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Relay Ltd",
            tradingName = "Relay",
            annualRevenue = 100m,
            registrationNumber = "REG-RELAY-1",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = created!.Id;

        using IServiceScope scope = Services.CreateScope();
        OutboxProcessor processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
        int processedCount = await processor.ProcessPendingAsync();

        processedCount.ShouldBeGreaterThanOrEqualTo(1);

        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        OutboxMessage outboxMessage = await dbContext.OutboxMessages
            .Where(message => message.Type == "CustomerCreatedDomainEvent" && message.Content.Contains(companyId.ToString()))
            .SingleAsync();
        outboxMessage.ProcessedOnUtc.ShouldNotBeNull();
        outboxMessage.Error.ShouldBeNull();

        string rabbitMqUri = scope.ServiceProvider.GetRequiredService<IConfiguration>()["RabbitMq:Uri"]!;
        var connectionFactory = new ConnectionFactory { Uri = new Uri(rabbitMqUri) };
        await using IConnection connection = await connectionFactory.CreateConnectionAsync();
        await using IChannel channel = await connection.CreateChannelAsync();

        BasicGetResult? match = null;
        for (int attempt = 0; attempt < 100; attempt++)
        {
            BasicGetResult? result = await channel.BasicGetAsync("customers.sync", autoAck: true);
            if (result is null)
            {
                break;
            }

            if (Encoding.UTF8.GetString(result.Body.ToArray()).Contains(companyId.ToString()))
            {
                match = result;
                break;
            }
        }

        match.ShouldNotBeNull();
        match.RoutingKey.ShouldBe("customer.created");
    }
}
