using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

[Collection(nameof(ReplicaIntegrationTestCollection))]
public sealed class CustomerEventsReplicaSearchV9Tests(ReplicaIntegrationTestWebAppFactory factory)
{
    private static readonly TimeSpan PollTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(250);

    private readonly HttpClient _httpClient = factory.CreateClient();

    private sealed record AccessTokens(string AccessToken, string RefreshToken);
    private sealed record CreatePersonResponseDto(Guid Id);
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(int Type, Guid CustomerId, string Name, string TradingName);
    private sealed record StatDto(int? CustomerEventsReplica);

    [Fact]
    public async Task Search_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await _httpClient.GetAsync(
            $"customers/search-v9?tenantId={Guid.NewGuid()}&searchTerm=John");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Search_Should_ReturnProblem_WhenSearchTermIsEmpty()
    {
        await AuthenticateAsync();

        HttpResponseMessage response = await _httpClient.GetAsync(
            $"customers/search-v9?tenantId={Guid.NewGuid()}&searchTerm=");

        response.IsSuccessStatusCode.ShouldBeFalse();
    }

    [Fact]
    public async Task CreatePerson_Should_EventuallyBeSearchableViaV9_OnceReplicated()
    {
        await AuthenticateAsync();
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await _httpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Replicated",
            lastName = "Person"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();

        CustomerSearchResultDto? found = await PollUntilFoundAsync(tenantId, "Replicated", created!.Id);

        found.ShouldNotBeNull();
        found.Name.ShouldBe("Replicated Person");
    }

    [Fact]
    public async Task CreatePerson_Should_EventuallyGrowCustomerEventsReplicaStatCount_OnceReplicated()
    {
        await AuthenticateAsync();
        var tenantId = Guid.NewGuid();

        int? beforeNullable = (await GetStatAsync()).CustomerEventsReplica;
        beforeNullable.ShouldNotBeNull();
        int before = beforeNullable.Value;

        HttpResponseMessage createResponse = await _httpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Stat",
            lastName = "Replicated"
        });
        createResponse.EnsureSuccessStatusCode();

        int? after = await PollUntilStatGrowsAsync(before);

        after.ShouldNotBeNull();
        after.ShouldBe(before + 1);
    }

    private async Task<int?> PollUntilStatGrowsAsync(int before)
    {
        DateTime deadline = DateTime.UtcNow.Add(PollTimeout);

        while (DateTime.UtcNow < deadline)
        {
            int current = (await GetStatAsync()).CustomerEventsReplica.GetValueOrDefault();
            if (current > before)
            {
                return current;
            }

            await Task.Delay(PollInterval);
        }

        return null;
    }

    private async Task<StatDto> GetStatAsync()
    {
        HttpResponseMessage response = await _httpClient.GetAsync("customers/stat");
        response.EnsureSuccessStatusCode();

        StatDto? stat = await response.Content.ReadFromJsonAsync<StatDto>();
        return stat!;
    }

    private async Task<CustomerSearchResultDto?> PollUntilFoundAsync(Guid tenantId, string searchTerm, Guid customerId)
    {
        DateTime deadline = DateTime.UtcNow.Add(PollTimeout);

        while (DateTime.UtcNow < deadline)
        {
            HttpResponseMessage response = await _httpClient.GetAsync(
                $"customers/search-v9?tenantId={tenantId}&searchTerm={searchTerm}");
            response.EnsureSuccessStatusCode();

            CustomerSearchResponseDto? searchResponse =
                await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

            CustomerSearchResultDto? match = searchResponse?.Result.Find(r => r.CustomerId == customerId);
            if (match is not null)
            {
                return match;
            }

            await Task.Delay(PollInterval);
        }

        return null;
    }

    private async Task AuthenticateAsync()
    {
        string email = $"test-{Guid.NewGuid():N}@example.com";

        HttpResponseMessage registerResponse = await _httpClient.PostAsJsonAsync("users/register", new
        {
            email,
            firstName = "Test",
            lastName = "User",
            password = "Password123"
        });
        registerResponse.EnsureSuccessStatusCode();

        HttpResponseMessage loginResponse = await _httpClient.PostAsJsonAsync(
            "users/login",
            new { email, password = "Password123" });
        loginResponse.EnsureSuccessStatusCode();

        AccessTokens? tokens = await loginResponse.Content.ReadFromJsonAsync<AccessTokens>();

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
    }
}
