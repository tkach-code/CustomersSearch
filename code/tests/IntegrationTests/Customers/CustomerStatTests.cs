using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class CustomerStatTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record StatDto(
        int Persons,
        int Companies,
        int Schools,
        int Governments,
        int Total,
        int SearchSnapshot,
        int CustomerEvents,
        int? CustomerEventsReplica,
        int SearchIndex);

    [Fact]
    public async Task Stat_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.GetAsync("customers/stat");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Stat_Should_ReflectSeededCustomers()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        StatDto? before = await (await HttpClient.GetAsync("customers/stat"))
            .Content.ReadFromJsonAsync<StatDto>();
        before.ShouldNotBeNull();

        HttpResponseMessage seed = await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 2, companies = 3, schools = 1, governments = 4, tenantId = Guid.NewGuid() });
        seed.EnsureSuccessStatusCode();

        StatDto? after = await (await HttpClient.GetAsync("customers/stat"))
            .Content.ReadFromJsonAsync<StatDto>();

        after.ShouldNotBeNull();
        after.Persons.ShouldBe(before.Persons + 2);
        after.Companies.ShouldBe(before.Companies + 3);
        after.Schools.ShouldBe(before.Schools + 1);
        after.Governments.ShouldBe(before.Governments + 4);
        after.Total.ShouldBe(before.Total + 10);
    }

    [Fact]
    public async Task Stat_Should_ReportSearchSnapshotCount_MatchingLoadedSnapshot()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 2, companies = 1, school = 1, governments = 1, tenantId = Guid.NewGuid() });

        HttpResponseMessage load = await HttpClient.PostAsync("customers/search-v3/load", null);
        load.EnsureSuccessStatusCode();

        StatDto? stat = await (await HttpClient.GetAsync("customers/stat"))
            .Content.ReadFromJsonAsync<StatDto>();

        stat.ShouldNotBeNull();
        stat.SearchSnapshot.ShouldBe(stat.Total);
    }

    [Fact]
    public async Task Stat_Should_ReportCustomerEventsCount_GrowingWithSeededCustomers()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        StatDto? before = await (await HttpClient.GetAsync("customers/stat"))
            .Content.ReadFromJsonAsync<StatDto>();
        before.ShouldNotBeNull();

        HttpResponseMessage seed = await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 2, companies = 1, schools = 1, governments = 1, tenantId = Guid.NewGuid() });
        seed.EnsureSuccessStatusCode();

        StatDto? after = await (await HttpClient.GetAsync("customers/stat"))
            .Content.ReadFromJsonAsync<StatDto>();

        after.ShouldNotBeNull();
        after.CustomerEvents.ShouldBe(before.CustomerEvents + 5);

        after.CustomerEventsReplica.ShouldBeNull();
    }

    [Fact]
    public async Task Stat_Should_ReportSearchIndexCount_MatchingLoadedIndex()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 2, companies = 1, schools = 1, governments = 1, tenantId = Guid.NewGuid() });

        HttpResponseMessage snapshotLoad = await HttpClient.PostAsync("customers/search-v3/load", null);
        snapshotLoad.EnsureSuccessStatusCode();

        HttpResponseMessage indexLoad = await HttpClient.PostAsync("customers/search-v6/load", null);
        indexLoad.EnsureSuccessStatusCode();

        StatDto? stat = await (await HttpClient.GetAsync("customers/stat"))
            .Content.ReadFromJsonAsync<StatDto>();

        stat.ShouldNotBeNull();
        stat.SearchIndex.ShouldBe(stat.SearchSnapshot);
    }
}
