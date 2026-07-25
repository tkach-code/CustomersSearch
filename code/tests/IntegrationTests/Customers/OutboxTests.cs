using System.Net.Http.Json;
using System.Text.Json;
using Domain.Customers;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Customers;

public sealed class OutboxTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CreateCompanyResponseDto(Guid Id);

    private sealed record OutboxRow(string Type, string Content, bool ProcessedOnUtcIsNull);

    [Fact]
    public async Task CreateCompany_Should_WriteUnprocessedOutboxMessage_WithMatchingCustomerId()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Outbox Ltd",
            tradingName = "Outbox",
            annualRevenue = 100m,
            registrationNumber = "REG-OUTBOX-1",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = created!.Id;

        List<OutboxRow> rows = await GetOutboxRowsAsync("CustomerCreatedDomainEvent");
        rows.ShouldContain(row => row.Content.Contains(companyId.ToString()) && row.ProcessedOnUtcIsNull);
    }

    [Fact]
    public async Task UpdateCompany_Should_WriteOutboxMessage_InAdditionToTheCreatedOne()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Outbox Ltd",
            tradingName = "Outbox",
            annualRevenue = 100m,
            registrationNumber = "REG-OUTBOX-2",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = created!.Id;

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/companies/{companyId}?tenantId={tenantId}",
            new
            {
                status = "Active",
                registeredName = "Outbox Updated Ltd",
                tradingName = "Outbox",
                annualRevenue = 200m,
                registrationNumber = "REG-OUTBOX-2",
                countryOfRegistration = "GBR"
            });
        updateResponse.EnsureSuccessStatusCode();

        List<OutboxRow> createdRows = await GetOutboxRowsAsync("CustomerCreatedDomainEvent");
        createdRows.ShouldContain(row => row.Content.Contains(companyId.ToString()));

        List<OutboxRow> updatedRows = await GetOutboxRowsAsync("CustomerUpdatedDomainEvent");
        updatedRows.ShouldContain(row => row.Content.Contains(companyId.ToString()));
    }

    [Fact]
    public async Task DeleteCompany_Should_WriteOutboxMessage_WithTenantIdAndTypeInThePayload()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Outbox Ltd",
            tradingName = "Outbox",
            annualRevenue = 100m,
            registrationNumber = "REG-OUTBOX-3",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = created!.Id;

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync($"customers/companies/{companyId}?tenantId={tenantId}");
        deleteResponse.EnsureSuccessStatusCode();

        List<OutboxRow> rows = await GetOutboxRowsAsync("CustomerDeletedDomainEvent");
        OutboxRow row = rows.Where(r => r.Content.Contains(companyId.ToString())).ShouldHaveSingleItem();

        using var payload = JsonDocument.Parse(row.Content);
        payload.RootElement.GetProperty("CustomerId").GetGuid().ShouldBe(companyId);
        payload.RootElement.GetProperty("TenantId").GetGuid().ShouldBe(tenantId);
        payload.RootElement.GetProperty("Type").GetInt32().ShouldBe((int)CustomerType.Company);
    }

    private async Task<List<OutboxRow>> GetOutboxRowsAsync(string type)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.OutboxMessages
            .Where(message => message.Type == type)
            .Select(message => new OutboxRow(message.Type, message.Content, message.ProcessedOnUtc == null))
            .ToListAsync();
    }
}
