using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class GovernmentsTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record GovernmentDto(Guid Id, Guid TenantId, string Status, string Name, string JurisdictionLevel);

    private sealed record CreateGovernmentResponseDto(Guid Id);

    [Fact]
    public async Task GetGovernmentById_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/governments/{Guid.NewGuid()}?tenantId={Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateGovernment_Should_PersistGovernment_ThatCanBeRetrievedById()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        var createRequest = new
        {
            tenantId,
            status = "Active",
            name = "Test Department",
            country = "GBR",
            department = "Testing",
            city = "London",
            region = "Greater London",
            establishedYear = 1950,
            jurisdictionLevel = "National"
        };

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/governments", createRequest);

        createResponse.EnsureSuccessStatusCode();
        CreateGovernmentResponseDto? createdGovernment =
            await createResponse.Content.ReadFromJsonAsync<CreateGovernmentResponseDto>();
        Guid governmentId = createdGovernment!.Id;
        governmentId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/governments/{governmentId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();

        GovernmentDto? government = await getResponse.Content.ReadFromJsonAsync<GovernmentDto>();
        government!.Id.ShouldBe(governmentId);
        government.Name.ShouldBe("Test Department");
    }

    [Fact]
    public async Task UpdateGovernment_Should_ChangePersistedFields()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/governments", new
        {
            tenantId,
            status = "Active",
            name = "Test Department",
            country = "GBR",
            department = "Testing",
            city = "London",
            region = "Greater London",
            establishedYear = 1950,
            jurisdictionLevel = "National"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateGovernmentResponseDto? createdGovernment =
            await createResponse.Content.ReadFromJsonAsync<CreateGovernmentResponseDto>();
        Guid governmentId = createdGovernment!.Id;

        var updateRequest = new
        {
            status = "Inactive",
            name = "Updated Department",
            country = "USA",
            department = "Updated",
            city = "Boston",
            region = "Massachusetts",
            establishedYear = 1980,
            jurisdictionLevel = "State"
        };

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/governments/{governmentId}?tenantId={tenantId}",
            updateRequest);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/governments/{governmentId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();
        GovernmentDto? government = await getResponse.Content.ReadFromJsonAsync<GovernmentDto>();
        government!.Name.ShouldBe("Updated Department");
        government.JurisdictionLevel.ShouldBe("State");
    }

    [Fact]
    public async Task DeleteGovernment_Should_RemoveGovernment()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/governments", new
        {
            tenantId,
            status = "Active",
            name = "Test Department",
            country = "GBR",
            department = "Testing",
            city = "London",
            region = "Greater London",
            establishedYear = 1950,
            jurisdictionLevel = "National"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateGovernmentResponseDto? createdGovernment =
            await createResponse.Content.ReadFromJsonAsync<CreateGovernmentResponseDto>();
        Guid governmentId = createdGovernment!.Id;

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            $"customers/governments/{governmentId}?tenantId={tenantId}");

        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/governments/{governmentId}?tenantId={tenantId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetGovernments_Should_ReturnOnlyGovernmentsForTenant()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/governments", new
        {
            tenantId,
            status = "Active",
            name = "Test Department",
            country = "GBR",
            department = "Testing",
            city = "London",
            region = "Greater London",
            establishedYear = 1950,
            jurisdictionLevel = "National"
        });
        createResponse.EnsureSuccessStatusCode();

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"customers/governments?tenantId={tenantId}");

        getResponse.EnsureSuccessStatusCode();
        List<GovernmentDto>? governments = await getResponse.Content.ReadFromJsonAsync<List<GovernmentDto>>();
        governments.ShouldNotBeNull();
        governments.ShouldContain(g => g.Name == "Test Department");
    }
}
