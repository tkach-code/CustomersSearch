using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests;

[Collection(nameof(WorkerIntegrationTestCollection))]
public sealed class WorkerRootTests(WorkerIntegrationTestWebAppFactory factory)
{
    private sealed record AppInfoDto(string AppName, string ServerName, DateTime ResponseDateTimeUtc);

    [Fact]
    public async Task GetRoot_Should_ReturnAppInfo_WithoutAuthentication()
    {
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        AppInfoDto? info = await response.Content.ReadFromJsonAsync<AppInfoDto>();

        info.ShouldNotBeNull();
        info.AppName.ShouldBe("Worker");
        info.ServerName.ShouldNotBeNullOrWhiteSpace();
        info.ResponseDateTimeUtc.ShouldBeInRange(
            DateTime.UtcNow.AddMinutes(-1),
            DateTime.UtcNow.AddMinutes(1));
    }
}
