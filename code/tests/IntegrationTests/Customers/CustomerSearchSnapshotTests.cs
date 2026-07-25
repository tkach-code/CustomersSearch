using System.Net;
using System.Net.Http.Json;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Customers;

public sealed class CustomerSearchSnapshotTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(
        int Type,
        Guid CustomerId,
        string Name,
        string TradingName,
        DateTime CreatedDate,
        Guid TenantId);

    private sealed record LoadResultDto(int Copied, int Total);

    private sealed record ClearResultDto(int Deleted);

    [Theory]
    [InlineData("customers/search-v3/clear")]
    [InlineData("customers/search-v3/load")]
    public async Task SnapshotEndpoints_Should_ReturnUnauthorized_WhenTokenIsMissing(string route)
    {
        HttpResponseMessage response = await HttpClient.PostAsync(route, null);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Load_Should_PopulateSnapshot_SoSearchV3FindsSeededCustomer()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        string lastName = $"Loaded{Guid.NewGuid():N}";
        await SeedPersonCustomerAsync(tenantId, "Snapshot", lastName);

        (await SearchAsync(tenantId, lastName)).Result.ShouldBeEmpty();

        HttpResponseMessage response = await HttpClient.PostAsync("customers/search-v3/load", null);

        response.EnsureSuccessStatusCode();
        LoadResultDto? load = await response.Content.ReadFromJsonAsync<LoadResultDto>();
        load.ShouldNotBeNull();
        load.Copied.ShouldBeGreaterThanOrEqualTo(1);
        load.Total.ShouldBeGreaterThanOrEqualTo(1);

        CustomerSearchResponseDto? searchResponse = await SearchAsync(tenantId, lastName);
        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldContain(r => r.Name == $"Snapshot {lastName}");
    }

    [Fact]
    public async Task Clear_Should_EmptySnapshot_SoSearchV3ReturnsNothing()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        string lastName = $"Cleared{Guid.NewGuid():N}";
        await SeedPersonCustomerAsync(tenantId, "Snapshot", lastName);

        HttpResponseMessage loadResponse = await HttpClient.PostAsync("customers/search-v3/load", null);
        loadResponse.EnsureSuccessStatusCode();
        (await SearchAsync(tenantId, lastName)).Result.ShouldNotBeEmpty();

        HttpResponseMessage clearResponse = await HttpClient.PostAsync("customers/search-v3/clear", null);

        clearResponse.EnsureSuccessStatusCode();
        ClearResultDto? clear = await clearResponse.Content.ReadFromJsonAsync<ClearResultDto>();
        clear.ShouldNotBeNull();
        clear.Deleted.ShouldBeGreaterThanOrEqualTo(1);

        (await SearchAsync(tenantId, lastName)).Result.ShouldBeEmpty();
    }

    private async Task<CustomerSearchResponseDto> SearchAsync(Guid tenantId, string searchTerm)
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/search-v3?tenantId={tenantId}&searchTerm={searchTerm}");
        response.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse =
            await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResponse.ShouldNotBeNull();
        return searchResponse;
    }

    private async Task SeedPersonCustomerAsync(Guid tenantId, string firstName, string lastName)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var customerId = Guid.NewGuid();

        await context.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "Customers" ("Id", "Created", "TenantId", "Status", "Type")
            VALUES ({0}, now(), {1}, 'Active', 'Person')
            """,
            customerId, tenantId);

        await context.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "PersonDetails" ("CustomerId", "FirstName", "LastName")
            VALUES ({0}, {1}, {2})
            """,
            customerId, firstName, lastName);
    }
}
