using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class CustomerSeedTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CountsDto(int Persons, int Companies, int Schools, int Governments, int Total);

    private sealed record SeedResponseDto(Guid TenantId, CountsDto Generated, CountsDto TotalsInDatabase);

    [Fact]
    public async Task Seed_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 1, companies = 1, school = 1, governments = 1 });

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Seed_Should_ReturnBadRequest_WhenAllCountsAreZero()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 0, companies = 0, school = 0, governments = 0 });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Seed_Should_GenerateRequestedCustomers_AndReportGrowingTotals()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();

        HttpResponseMessage firstResponse = await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 2, companies = 2, schools = 2, governments = 2, tenantId });

        firstResponse.EnsureSuccessStatusCode();
        SeedResponseDto? first = await firstResponse.Content.ReadFromJsonAsync<SeedResponseDto>();

        first.ShouldNotBeNull();
        first.TenantId.ShouldBe(tenantId);
        first.Generated.ShouldBe(new CountsDto(2, 2, 2, 2, 8));
        first.TotalsInDatabase.Persons.ShouldBeGreaterThanOrEqualTo(2);

        HttpResponseMessage secondResponse = await HttpClient.PostAsJsonAsync(
            "customers/seed",
            new { persons = 3, companies = 0, school = 0, governments = 0, tenantId });

        secondResponse.EnsureSuccessStatusCode();
        SeedResponseDto? second = await secondResponse.Content.ReadFromJsonAsync<SeedResponseDto>();

        second.ShouldNotBeNull();
        second.Generated.Persons.ShouldBe(3);
        second.Generated.Total.ShouldBe(3);
        second.TotalsInDatabase.Persons.ShouldBeGreaterThanOrEqualTo(first.TotalsInDatabase.Persons + 3);
    }
}
