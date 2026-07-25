using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests;

public sealed class RootTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record AppInfoDto(string AppName, string ServerName, DateTime ResponseDateTimeUtc);

    [Fact]
    public async Task GetRoot_Should_ReturnAppInfo_WithoutAuthentication()
    {
        HttpResponseMessage response = await HttpClient.GetAsync("/");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        AppInfoDto? info = await response.Content.ReadFromJsonAsync<AppInfoDto>();

        info.ShouldNotBeNull();
        info.AppName.ShouldBe("Web.Api");
        info.ServerName.ShouldNotBeNullOrWhiteSpace();
        info.ResponseDateTimeUtc.ShouldBeInRange(
            DateTime.UtcNow.AddMinutes(-1),
            DateTime.UtcNow.AddMinutes(1));
    }
}
