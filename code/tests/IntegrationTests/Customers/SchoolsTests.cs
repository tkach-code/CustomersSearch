using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class SchoolsTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record SchoolDto(Guid Id, Guid TenantId, string Status, string Name, int StudentsNumber);

    private sealed record CreateSchoolResponseDto(Guid Id);

    [Fact]
    public async Task GetSchoolById_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/schools/{Guid.NewGuid()}?tenantId={Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateSchool_Should_PersistSchool_ThatCanBeRetrievedById()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        var createRequest = new
        {
            tenantId,
            status = "Active",
            name = "Test University",
            studentsNumber = 100,
            country = "GBR",
            city = "London",
            foundedYear = 1900,
            accreditationStatus = "Accredited"
        };

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/schools", createRequest);

        createResponse.EnsureSuccessStatusCode();
        CreateSchoolResponseDto? createdSchool =
            await createResponse.Content.ReadFromJsonAsync<CreateSchoolResponseDto>();
        Guid schoolId = createdSchool!.Id;
        schoolId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/schools/{schoolId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();

        SchoolDto? school = await getResponse.Content.ReadFromJsonAsync<SchoolDto>();
        school!.Id.ShouldBe(schoolId);
        school.Name.ShouldBe("Test University");
    }

    [Fact]
    public async Task UpdateSchool_Should_ChangePersistedFields()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/schools", new
        {
            tenantId,
            status = "Active",
            name = "Test University",
            studentsNumber = 100,
            country = "GBR",
            city = "London",
            foundedYear = 1900,
            accreditationStatus = "Accredited"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateSchoolResponseDto? createdSchool =
            await createResponse.Content.ReadFromJsonAsync<CreateSchoolResponseDto>();
        Guid schoolId = createdSchool!.Id;

        var updateRequest = new
        {
            status = "Inactive",
            name = "Updated University",
            studentsNumber = 200,
            country = "USA",
            city = "Boston",
            foundedYear = 1950,
            accreditationStatus = "Pending"
        };

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/schools/{schoolId}?tenantId={tenantId}",
            updateRequest);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/schools/{schoolId}?tenantId={tenantId}");
        getResponse.EnsureSuccessStatusCode();
        SchoolDto? school = await getResponse.Content.ReadFromJsonAsync<SchoolDto>();
        school!.Name.ShouldBe("Updated University");
        school.StudentsNumber.ShouldBe(200);
    }

    [Fact]
    public async Task DeleteSchool_Should_RemoveSchool()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/schools", new
        {
            tenantId,
            status = "Active",
            name = "Test University",
            studentsNumber = 100,
            country = "GBR",
            city = "London",
            foundedYear = 1900,
            accreditationStatus = "Accredited"
        });
        createResponse.EnsureSuccessStatusCode();
        CreateSchoolResponseDto? createdSchool =
            await createResponse.Content.ReadFromJsonAsync<CreateSchoolResponseDto>();
        Guid schoolId = createdSchool!.Id;

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            $"customers/schools/{schoolId}?tenantId={tenantId}");

        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage getResponse = await HttpClient.GetAsync(
            $"customers/schools/{schoolId}?tenantId={tenantId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetSchools_Should_ReturnOnlySchoolsForTenant()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/schools", new
        {
            tenantId,
            status = "Active",
            name = "Test University",
            studentsNumber = 100,
            country = "GBR",
            city = "London",
            foundedYear = 1900,
            accreditationStatus = "Accredited"
        });
        createResponse.EnsureSuccessStatusCode();

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"customers/schools?tenantId={tenantId}");

        getResponse.EnsureSuccessStatusCode();
        List<SchoolDto>? schools = await getResponse.Content.ReadFromJsonAsync<List<SchoolDto>>();
        schools.ShouldNotBeNull();
        schools.ShouldContain(e => e.Name == "Test University");
    }
}
