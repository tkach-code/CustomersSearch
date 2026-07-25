using System.Net;
using System.Net.Http.Json;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Customers;

public sealed class CustomersSearchTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(
        int Type,
        Guid CustomerId,
        string Name,
        string TradingName,
        DateTime CreatedDate,
        Guid TenantId);

    [Theory]
    [InlineData("customers/search-v1")]
    [InlineData("customers/search-v2")]
    [InlineData("customers/search-v3")]
    [InlineData("customers/search-v4")]
    [InlineData("customers/search-v5")]
    [InlineData("customers/search-v6")]
    [InlineData("customers/search-v7")]
    [InlineData("customers/search-v8")]
    public async Task Search_Should_ReturnUnauthorized_WhenTokenIsMissing(string route)
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"{route}?tenantId={Guid.NewGuid()}&searchTerm=John");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("customers/search-v1")]
    [InlineData("customers/search-v2")]
    [InlineData("customers/search-v3")]
    [InlineData("customers/search-v4")]
    [InlineData("customers/search-v5")]
    [InlineData("customers/search-v6")]
    [InlineData("customers/search-v7")]
    [InlineData("customers/search-v8")]
    public async Task Search_Should_ReturnProblem_WhenSearchTermIsEmpty(string route)
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        HttpResponseMessage response = await HttpClient.GetAsync($"{route}?tenantId={Guid.NewGuid()}&searchTerm=");

        response.IsSuccessStatusCode.ShouldBeFalse();
    }

    [Theory]
    [InlineData("customers/search-v1")]
    [InlineData("customers/search-v2")]
    [InlineData("customers/search-v3")]
    [InlineData("customers/search-v4")]
    [InlineData("customers/search-v5")]
    [InlineData("customers/search-v7")]
    [InlineData("customers/search-v8")]
    public async Task Search_Should_FindMatchingPersonCustomer_ByName(string route)
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "Integration", "Tester");

        HttpResponseMessage response = await HttpClient.GetAsync(
            $"{route}?tenantId={tenantId}&searchTerm=Integration");

        response.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse =
            await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldContain(r => r.CustomerId == customerId && r.Name == "Integration Tester");
    }

    [Theory]
    [InlineData("customers/search-v1")]
    [InlineData("customers/search-v2")]
    [InlineData("customers/search-v3")]
    [InlineData("customers/search-v4")]
    [InlineData("customers/search-v5")]
    [InlineData("customers/search-v7")]
    [InlineData("customers/search-v8")]
    public async Task Search_Should_ReturnEmpty_WhenNoCustomerMatchesTenant(string route)
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        HttpResponseMessage response = await HttpClient.GetAsync(
            $"{route}?tenantId={Guid.NewGuid()}&searchTerm=NoSuchCustomer");

        response.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse =
            await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("customers/search-v1")]
    [InlineData("customers/search-v2")]
    [InlineData("customers/search-v3")]
    [InlineData("customers/search-v4")]
    [InlineData("customers/search-v7")]
    [InlineData("customers/search-v8")]
    public async Task Search_Should_MatchCaseInsensitivePartialTerm(string route)
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "hEllo", "Tester");

        HttpResponseMessage response = await HttpClient.GetAsync(
            $"{route}?tenantId={tenantId}&searchTerm=ell");

        response.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse =
            await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResponse.ShouldNotBeNull();
        searchResponse.Result.ShouldContain(r => r.CustomerId == customerId);
    }

    [Fact]
    public async Task Search_V5_Should_MatchWholeWordPrefix_ButNotMidWordSubstring()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "hEllo", "Tester");

        HttpResponseMessage prefixResponse = await HttpClient.GetAsync(
            $"customers/search-v5?tenantId={tenantId}&searchTerm=hEl");

        HttpResponseMessage midWordResponse = await HttpClient.GetAsync(
            $"customers/search-v5?tenantId={tenantId}&searchTerm=ell");

        prefixResponse.EnsureSuccessStatusCode();
        CustomerSearchResponseDto? prefixResult =
            await prefixResponse.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();
        prefixResult.ShouldNotBeNull();
        prefixResult.Result.ShouldContain(r => r.CustomerId == customerId);

        midWordResponse.EnsureSuccessStatusCode();
        CustomerSearchResponseDto? midWordResult =
            await midWordResponse.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();
        midWordResult.ShouldNotBeNull();
        midWordResult.Result.ShouldNotContain(r => r.CustomerId == customerId);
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

        await DatabaseScriptRunner.ApplySearchReadModelBackfillScriptAsync(context);

        return customerId;
    }
}
