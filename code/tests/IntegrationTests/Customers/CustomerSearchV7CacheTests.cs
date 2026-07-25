using System.Net.Http.Json;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Customers;

public sealed class CustomerSearchV7CacheTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(int Type, Guid CustomerId, string Name);

    [Fact]
    public async Task Search_Should_ServeStaleCachedResult_UntilCacheEntryExpiresOrIsInvalidated()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "Integration", "Tester");

        CustomerSearchResponseDto? firstRead = await SearchAsync(tenantId, "Integration");

        firstRead.ShouldNotBeNull();
        firstRead.Result.ShouldContain(r => r.CustomerId == customerId && r.Name == "Integration Tester");

        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.ExecuteSqlRawAsync(
            """UPDATE "CustomerSearch" SET "Name" = {0}, "SearchText" = lower({0}) WHERE "CustomerId" = {1}""",
            "Renamed Customer", customerId);

        CustomerSearchResponseDto? secondRead = await SearchAsync(tenantId, "Integration");

        secondRead.ShouldNotBeNull();
        secondRead.Result.ShouldContain(r => r.CustomerId == customerId && r.Name == "Integration Tester");
    }

    private async Task<CustomerSearchResponseDto?> SearchAsync(Guid tenantId, string searchTerm)
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/search-v7?tenantId={tenantId}&searchTerm={searchTerm}");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();
    }

    private async Task<Guid> SeedPersonCustomerAsync(Guid tenantId, string firstName, string lastName)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var customerId = Guid.NewGuid();

        await context.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "Customers" ("Id", "Created", "TenantId", "Status", "Type")
            VALUES ({0}, now(), {1}, 'Active', 'Person')
            """,
            customerId, tenantId);

        await context.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "PersonDetails" ("CustomerId", "FirstName", "LastName")
            VALUES ({0}, {1}, {2})
            """,
            customerId, firstName, lastName);

        await DatabaseScriptRunner.ApplySearchReadModelBackfillScriptAsync(context);

        return customerId;
    }
}
