using System.Net.Http.Json;
using Infrastructure.Database;
using Infrastructure.Messaging;
using Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Messaging;

public sealed class CustomerEventConsumerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CreateCompanyResponseDto(Guid Id);

    [Fact]
    public async Task Consumer_Should_DequeueCreatedMessage_AndUpsertReadModelRow()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Consumer Ltd",
            tradingName = "Consumer",
            annualRevenue = 100m,
            registrationNumber = "REG-CONSUMER-1",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = created!.Id;

        using IServiceScope scope = Services.CreateScope();
        CustomerEventConsumer consumer = scope.ServiceProvider.GetRequiredService<CustomerEventConsumer>();

        await consumer.StartConsumingAsync();
        try
        {
            OutboxProcessor processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
            await processor.ProcessPendingAsync();

            bool found = await PollUntilAsync(async () =>
            {
                using IServiceScope pollScope = Services.CreateScope();
                ApplicationDbContext dbContext = pollScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                int count = await dbContext.Database
                    .SqlQueryRaw<int>(
                        """SELECT COUNT(*)::int AS "Value" FROM "CustomerSearch" WHERE "CustomerId" = {0}""",
                        companyId)
                    .SingleAsync();

                return count == 1;
            });

            found.ShouldBeTrue();
        }
        finally
        {
            await consumer.StopConsumingAsync();
        }
    }

    [Fact]
    public async Task Consumer_Should_DequeueDeletedMessage_AndRemoveReadModelRow()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Consumer Delete Ltd",
            tradingName = "ConsumerDelete",
            annualRevenue = 100m,
            registrationNumber = "REG-CONSUMER-2",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = created!.Id;

        using IServiceScope scope = Services.CreateScope();
        CustomerEventConsumer consumer = scope.ServiceProvider.GetRequiredService<CustomerEventConsumer>();
        OutboxProcessor processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();

        await consumer.StartConsumingAsync();
        try
        {
            await processor.ProcessPendingAsync();
            await PollUntilAsync(() => RowExistsAsync(companyId));

            HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
                $"customers/companies/{companyId}?tenantId={tenantId}");
            deleteResponse.EnsureSuccessStatusCode();

            await processor.ProcessPendingAsync();

            bool removed = await PollUntilAsync(async () => !await RowExistsAsync(companyId));

            removed.ShouldBeTrue();
        }
        finally
        {
            await consumer.StopConsumingAsync();
        }
    }

    private async Task<bool> RowExistsAsync(Guid customerId)
    {
        using IServiceScope pollScope = Services.CreateScope();
        ApplicationDbContext dbContext = pollScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        int count = await dbContext.Database
            .SqlQueryRaw<int>(
                """SELECT COUNT(*)::int AS "Value" FROM "CustomerSearch" WHERE "CustomerId" = {0}""",
                customerId)
            .SingleAsync();

        return count == 1;
    }

    private static async Task<bool> PollUntilAsync(Func<Task<bool>> condition)
    {
        for (int attempt = 0; attempt < 50; attempt++)
        {
            if (await condition())
            {
                return true;
            }

            await Task.Delay(100);
        }

        return false;
    }
}
