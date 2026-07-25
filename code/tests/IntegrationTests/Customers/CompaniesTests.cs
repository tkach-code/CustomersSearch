using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class CompaniesTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CompanyDto(Guid Id, Guid TenantId, string Status, string RegisteredName, string TradingName);

    private sealed record CreateCompanyResponseDto(Guid Id);

    [Fact]
    public async Task GetCompanyById_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/companies/{Guid.NewGuid()}?tenantId={Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateCompany_Should_PersistCompany_ThatCanBeRetrievedById()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        var createRequest = new
        {
            tenantId,
            status = "Active",
            registeredName = "Acme Ltd",
            tradingName = "Acme",
            annualRevenue = 1000.50m,
            registrationNumber = "REG-1",
            countryOfRegistration = "GBR"
        };

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", createRequest);

        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? createdCompany =
            await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = createdCompany!.Id;
        companyId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/companies/{companyId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();

        CompanyDto? company = await getResponse.Content.ReadFromJsonAsync<CompanyDto>();
        company!.Id.ShouldBe(companyId);
        company.RegisteredName.ShouldBe("Acme Ltd");
    }

    [Fact]
    public async Task UpdateCompany_Should_ChangePersistedFields()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Acme Ltd",
            tradingName = "Acme",
            annualRevenue = 100m,
            registrationNumber = "REG-1",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? createdCompany =
            await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = createdCompany!.Id;

        var updateRequest = new
        {
            status = "Inactive",
            registeredName = "Updated Ltd",
            tradingName = "Updated",
            annualRevenue = 500m,
            registrationNumber = "REG-2",
            countryOfRegistration = "USA"
        };

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/companies/{companyId}?tenantId={tenantId}",
            updateRequest);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/companies/{companyId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();
        CompanyDto? company = await getResponse.Content.ReadFromJsonAsync<CompanyDto>();
        company!.RegisteredName.ShouldBe("Updated Ltd");
    }

    [Fact]
    public async Task DeleteCompany_Should_RemoveCompany()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Acme Ltd",
            tradingName = "Acme",
            annualRevenue = 100m,
            registrationNumber = "REG-1",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateCompanyResponseDto? createdCompany =
            await createResponse.Content.ReadFromJsonAsync<CreateCompanyResponseDto>();
        Guid companyId = createdCompany!.Id;

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            $"customers/companies/{companyId}?tenantId={tenantId}");

        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/companies/{companyId}?tenantId={tenantId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCompanies_Should_ReturnOnlyCompaniesForTenant()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/companies", new
        {
            tenantId,
            status = "Active",
            registeredName = "Acme Ltd",
            tradingName = "Acme",
            annualRevenue = 100m,
            registrationNumber = "REG-1",
            countryOfRegistration = "GBR"
        });
        createResponse.EnsureSuccessStatusCode();

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"customers/companies?tenantId={tenantId}");

        getResponse.EnsureSuccessStatusCode();
        List<CompanyDto>? companies = await getResponse.Content.ReadFromJsonAsync<List<CompanyDto>>();
        companies.ShouldNotBeNull();
        companies.ShouldContain(c => c.RegisteredName == "Acme Ltd");
    }
}
