using System.Net;
using System.Net.Http.Json;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Customers;

public sealed class CustomerEventsTriggerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CreatePersonResponseDto(Guid Id);
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(
        int Type,
        Guid CustomerId,
        string Name,
        string TradingName,
        DateTime CreatedDate,
        Guid TenantId);

    [Fact]
    public async Task CreatePerson_Should_BeSearchableViaV8_Immediately()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Trigger",
            lastName = "Synced"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();

        HttpResponseMessage searchResponse = await HttpClient.GetAsync(
            $"customers/search-v8?tenantId={tenantId}&searchTerm=Trigger");

        searchResponse.EnsureSuccessStatusCode();
        CustomerSearchResponseDto? searchResult =
            await searchResponse.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResult.ShouldNotBeNull();
        searchResult.Result.ShouldContain(r => r.CustomerId == created!.Id && r.Name == "Trigger Synced");
    }

    [Fact]
    public async Task UpdatePerson_Should_ReplaceSearchTextAndAdvanceUpdatedAt()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Before",
            lastName = "Update"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();
        Guid personId = created!.Id;

        DateTime updatedAtBeforeUpdate = await GetUpdatedAtAsync(personId);

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/persons/{personId}?tenantId={tenantId}",
            new { status = "Active", firstName = "After", lastName = "Update" });

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage newTermResponse = await HttpClient.GetAsync(
            $"customers/search-v8?tenantId={tenantId}&searchTerm=After");
        newTermResponse.EnsureSuccessStatusCode();
        CustomerSearchResponseDto? newTermResult =
            await newTermResponse.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();
        newTermResult.ShouldNotBeNull();
        newTermResult.Result.ShouldContain(r => r.CustomerId == personId);

        HttpResponseMessage oldTermResponse = await HttpClient.GetAsync(
            $"customers/search-v8?tenantId={tenantId}&searchTerm=Before");
        oldTermResponse.EnsureSuccessStatusCode();
        CustomerSearchResponseDto? oldTermResult =
            await oldTermResponse.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();
        oldTermResult.ShouldNotBeNull();
        oldTermResult.Result.ShouldNotContain(r => r.CustomerId == personId);

        DateTime updatedAtAfterUpdate = await GetUpdatedAtAsync(personId);
        updatedAtAfterUpdate.ShouldBeGreaterThan(updatedAtBeforeUpdate);
    }

    [Fact]
    public async Task DeletePerson_Should_SoftDeleteCustomerEventsRow_AndHideFromSearch()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "ToDelete",
            lastName = "Person"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();
        Guid personId = created!.Id;

        HttpResponseMessage deleteResponse = await HttpClient.DeleteAsync(
            $"customers/persons/{personId}?tenantId={tenantId}");

        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        HttpResponseMessage searchResponse = await HttpClient.GetAsync(
            $"customers/search-v8?tenantId={tenantId}&searchTerm=ToDelete");
        searchResponse.EnsureSuccessStatusCode();
        CustomerSearchResponseDto? searchResult =
            await searchResponse.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();
        searchResult.ShouldNotBeNull();
        searchResult.Result.ShouldNotContain(r => r.CustomerId == personId);

        bool isDeleted = await GetIsDeletedAsync(personId);
        isDeleted.ShouldBeTrue();

        DateTime? deletedAt = await GetDeletedAtAsync(personId);
        deletedAt.ShouldNotBeNull();
    }

    private async Task<DateTime> GetUpdatedAtAsync(Guid customerId)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Database
            .SqlQueryRaw<DateTime>(
                """SELECT "UpdatedAt" AS "Value" FROM "CustomerEvents" WHERE "CustomerId" = {0}""",
                customerId)
            .SingleAsync();
    }

    private async Task<bool> GetIsDeletedAsync(Guid customerId)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Database
            .SqlQueryRaw<bool>(
                """SELECT "IsDeleted" AS "Value" FROM "CustomerEvents" WHERE "CustomerId" = {0}""",
                customerId)
            .SingleAsync();
    }

    private async Task<DateTime?> GetDeletedAtAsync(Guid customerId)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        return await context.Database
            .SqlQueryRaw<DateTime?>(
                """SELECT "DeletedAt" AS "Value" FROM "CustomerEvents" WHERE "CustomerId" = {0}""",
                customerId)
            .SingleAsync();
    }
}
