using System.Net;
using System.Net.Http.Json;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Customers;

public sealed class CustomerSearchV6Tests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(
        int Type,
        Guid CustomerId,
        string Name,
        string TradingName,
        DateTime CreatedDate,
        Guid TenantId);

    private sealed record LoadResultDto(int Indexed);

    private sealed record ClearResultDto(int Deleted);

    [Theory]
    [InlineData("customers/search-v6/load")]
    [InlineData("customers/search-v6/clear")]
    public async Task SnapshotEndpoints_Should_ReturnUnauthorized_WhenTokenIsMissing(string route)
    {
        HttpResponseMessage response = await HttpClient.PostAsync(route, null);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Load_Should_IndexSeededCustomer_SoSearchV6FindsIt()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        string lastName = $"Indexed{Guid.NewGuid():N}"[..14];
        await SeedPersonCustomerAsync(tenantId, "Snapshot", lastName);

        HttpResponseMessage v3LoadResponse = await HttpClient.PostAsync("customers/search-v3/load", null);
        v3LoadResponse.EnsureSuccessStatusCode();

        (await SearchAsync(tenantId, lastName)).Result.ShouldBeEmpty();

        HttpResponseMessage response = await HttpClient.PostAsync("customers/search-v6/load", null);

        response.EnsureSuccessStatusCode();
        LoadResultDto? load = await response.Content.ReadFromJsonAsync<LoadResultDto>();
        load.ShouldNotBeNull();
        load.Indexed.ShouldBeGreaterThanOrEqualTo(1);

        CustomerSearchResponseDto? searchResponse = await SearchAsync(tenantId, lastName);
        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldContain(r => r.Name == $"Snapshot {lastName}");
    }

    [Fact]
    public async Task Clear_Should_EmptyIndex_SoSearchV6ReturnsNothing()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        string lastName = $"Cleared{Guid.NewGuid():N}"[..14];
        await SeedPersonCustomerAsync(tenantId, "Snapshot", lastName);

        HttpResponseMessage v3LoadResponse = await HttpClient.PostAsync("customers/search-v3/load", null);
        v3LoadResponse.EnsureSuccessStatusCode();

        HttpResponseMessage v6LoadResponse = await HttpClient.PostAsync("customers/search-v6/load", null);
        v6LoadResponse.EnsureSuccessStatusCode();
        (await SearchAsync(tenantId, lastName)).Result.ShouldNotBeEmpty();

        HttpResponseMessage clearResponse = await HttpClient.PostAsync("customers/search-v6/clear", null);

        clearResponse.EnsureSuccessStatusCode();
        ClearResultDto? clear = await clearResponse.Content.ReadFromJsonAsync<ClearResultDto>();
        clear.ShouldNotBeNull();
        clear.Deleted.ShouldBeGreaterThanOrEqualTo(1);

        (await SearchAsync(tenantId, lastName)).Result.ShouldBeEmpty();
    }

    [Fact]
    public async Task Search_V6_Should_MatchCaseInsensitiveSubstring()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "hEllo", "Tester");

        HttpResponseMessage v3LoadResponse = await HttpClient.PostAsync("customers/search-v3/load", null);
        v3LoadResponse.EnsureSuccessStatusCode();
        HttpResponseMessage v6LoadResponse = await HttpClient.PostAsync("customers/search-v6/load", null);
        v6LoadResponse.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse = await SearchAsync(tenantId, "ell");

        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldContain(r => r.CustomerId == customerId);
    }

    [Fact]
    public async Task Search_V6_Should_ReturnEmpty_WhenNoCustomerMatchesTenant()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        HttpResponseMessage v6LoadResponse = await HttpClient.PostAsync("customers/search-v6/load", null);
        v6LoadResponse.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse = await SearchAsync(Guid.NewGuid(), "NoSuchCustomer");

        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldBeEmpty();
    }

    private async Task<CustomerSearchResponseDto> SearchAsync(Guid tenantId, string searchTerm)
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/search-v6?tenantId={tenantId}&searchTerm={searchTerm}");
        response.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse =
            await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResponse.ShouldNotBeNull();
        return searchResponse;
    }

    private async Task<Guid> SeedPersonCustomerAsync(Guid tenantId, string firstName, string lastName)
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

        return customerId;
    }
}
