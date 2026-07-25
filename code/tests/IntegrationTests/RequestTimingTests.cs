using System.Globalization;
using System.Linq;

namespace IntegrationTests;

public sealed class RequestTimingTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private static string? Header(HttpResponseMessage response, string name) =>
        response.Headers.TryGetValues(name, out IEnumerable<string>? values)
            ? values.FirstOrDefault()
            : null;

    [Fact]
    public async Task Response_Should_IncludeTimingHeaders()
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"todos/{Guid.NewGuid()}");

        string? elapsed = Header(response, "X-Request-Elapsed");
        elapsed.ShouldNotBeNull();
        elapsed.ShouldEndWith("ms");

        double elapsedMs = double.Parse(
            elapsed[..^2], CultureInfo.InvariantCulture);
        elapsedMs.ShouldBeGreaterThanOrEqualTo(0);

        Header(response, "X-Trace-Id").ShouldNotBeNullOrWhiteSpace();
        Header(response, "X-Response-Time").ShouldNotBeNullOrWhiteSpace();

        Header(response, "X-Instance-Id").ShouldNotBeNullOrWhiteSpace();

        string? serverTiming = Header(response, "Server-Timing");
        serverTiming.ShouldNotBeNull();
        serverTiming.ShouldContain("total;dur=");
    }

    [Fact]
    public async Task Response_Should_IncludeDbAndHandlerBreakdown_ForRequestThatQueriesDatabase()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/search-v3?tenantId={Guid.NewGuid()}&searchTerm=Nobody");

        response.EnsureSuccessStatusCode();

        string? serverTiming = Header(response, "Server-Timing");
        serverTiming.ShouldNotBeNull();

        serverTiming.ShouldContain("handler;dur=");
        serverTiming.ShouldContain("db;dur=");
    }
}
