using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class PersonsTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record PersonDto(Guid Id, Guid TenantId, string Status, string FirstName, string LastName);

    private sealed record CreatePersonResponseDto(Guid Id);

    [Fact]
    public async Task GetPersonById_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/persons/{Guid.NewGuid()}?tenantId={Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreatePerson_Should_PersistPerson_ThatCanBeRetrievedById()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        var createRequest = new
        {
            tenantId,
            status = "Active",
            firstName = "Ada",
            lastName = "Lovelace"
        };

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", createRequest);

        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? createdPerson =
            await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();
        Guid personId = createdPerson!.Id;
        personId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/persons/{personId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();

        PersonDto? person = await getResponse.Content.ReadFromJsonAsync<PersonDto>();
        person!.Id.ShouldBe(personId);
        person.FirstName.ShouldBe("Ada");
        person.LastName.ShouldBe("Lovelace");
    }

    [Fact]
    public async Task UpdatePerson_Should_ChangePersistedFields()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Ada",
            lastName = "Lovelace"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? createdPerson =
            await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();
        Guid personId = createdPerson!.Id;

        var updateRequest = new
        {
            status = "Inactive",
            firstName = "Grace",
            lastName = "Hopper"
        };

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/persons/{personId}?tenantId={tenantId}",
            updateRequest);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/persons/{personId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();
        PersonDto? person = await getResponse.Content.ReadFromJsonAsync<PersonDto>();
        person!.FirstName.ShouldBe("Grace");
        person.LastName.ShouldBe("Hopper");
    }

    [Fact]
    public async Task DeletePerson_Should_RemovePerson()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Ada",
            lastName = "Lovelace"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? createdPerson =
            await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();
        Guid personId = createdPerson!.Id;

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            $"customers/persons/{personId}?tenantId={tenantId}");

        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/persons/{personId}?tenantId={tenantId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetPersons_Should_ReturnOnlyPersonsForTenant()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Ada",
            lastName = "Lovelace"
        });
        createResponse.EnsureSuccessStatusCode();

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"customers/persons?tenantId={tenantId}");

        getResponse.EnsureSuccessStatusCode();
        List<PersonDto>? persons = await getResponse.Content.ReadFromJsonAsync<List<PersonDto>>();
        persons.ShouldNotBeNull();
        persons.ShouldContain(p => p.FirstName == "Ada" && p.LastName == "Lovelace");
    }
}
