using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Search;
using Application.Customers.SyncCustomer;
using Domain.Customers;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel;
using System.Net.Http.Json;

namespace IntegrationTests.Customers;

public sealed class SyncCustomerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record CustomerSearchResponseDto(List<CustomerSearchResultDto> Result, int Count);
    private sealed record CustomerSearchResultDto(int Type, Guid CustomerId, string Name);

    [Fact]
    public async Task UpsertCustomerAsync_Should_WriteReadModelRow_ForSeededCustomer()
    {
        var tenantId = Guid.NewGuid();
        string lastName = $"Upsert{Guid.NewGuid():N}";
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "Sync", lastName);

        using IServiceScope scope = Services.CreateScope();
        ICustomerSearchReadModel readModel = scope.ServiceProvider.GetRequiredService<ICustomerSearchReadModel>();

        CustomerSyncInfo? info = await readModel.UpsertCustomerAsync(customerId);

        info.ShouldNotBeNull();
        info.TenantId.ShouldBe(tenantId);
        info.Type.ShouldBe(CustomerType.Person);

        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        List<string> names = await dbContext.Database
            .SqlQueryRaw<string>(
                """SELECT "Name" AS "Value" FROM "CustomerSearch" WHERE "CustomerId" = {0}""",
                customerId)
            .ToListAsync();
        names.ShouldContain($"Sync {lastName}");
    }

    [Fact]
    public async Task UpsertCustomerAsync_Should_ReturnNull_WhenCustomerDoesNotExist()
    {
        using IServiceScope scope = Services.CreateScope();
        ICustomerSearchReadModel readModel = scope.ServiceProvider.GetRequiredService<ICustomerSearchReadModel>();

        CustomerSyncInfo? info = await readModel.UpsertCustomerAsync(Guid.NewGuid());

        info.ShouldBeNull();
    }

    [Fact]
    public async Task SyncCustomerCommandHandler_Should_MakeCreatedCustomerSearchable_WithoutAFullLoad()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        string lastName = $"Sy{Guid.NewGuid():N}"[..14];
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "Created", lastName);

        using IServiceScope scope = Services.CreateScope();
        ICommandHandler<SyncCustomerCommand, SyncCustomerResponse> handler = scope.ServiceProvider
            .GetRequiredService<ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>>();

        Result<SyncCustomerResponse> result = await handler.Handle(
            new SyncCustomerCommand(customerId, CustomerSyncEventType.Created),
            CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Synced.ShouldBeTrue();

        CustomerSearchResponseDto? searchResponse = await SearchAsync(tenantId, lastName);
        searchResponse.Result.ShouldContain(r => r.CustomerId == customerId);
    }

    [Fact]
    public async Task SyncCustomerCommandHandler_Should_RemoveFromBothStores_WhenDeleted()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var tenantId = Guid.NewGuid();
        string lastName = $"De{Guid.NewGuid():N}"[..14];
        Guid customerId = await SeedPersonCustomerAsync(tenantId, "Deleted", lastName);

        using IServiceScope scope = Services.CreateScope();
        ICommandHandler<SyncCustomerCommand, SyncCustomerResponse> handler = scope.ServiceProvider
            .GetRequiredService<ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>>();

        await handler.Handle(
            new SyncCustomerCommand(customerId, CustomerSyncEventType.Created), CancellationToken.None);
        (await SearchAsync(tenantId, lastName)).Result.ShouldContain(r => r.CustomerId == customerId);

        Result<SyncCustomerResponse> result = await handler.Handle(
            new SyncCustomerCommand(customerId, CustomerSyncEventType.Deleted, tenantId, CustomerType.Person),
            CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Synced.ShouldBeTrue();
        (await SearchAsync(tenantId, lastName)).Result.ShouldNotContain(r => r.CustomerId == customerId);

        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        int remaining = await dbContext.Database
            .SqlQueryRaw<int>(
                """SELECT COUNT(*)::int AS "Value" FROM "CustomerSearch" WHERE "CustomerId" = {0}""",
                customerId)
            .SingleAsync();
        remaining.ShouldBe(0);
    }

    [Fact]
    public async Task SyncCustomerCommandHandler_Should_NoOp_WhenCustomerNeverExisted()
    {
        using IServiceScope scope = Services.CreateScope();
        ICommandHandler<SyncCustomerCommand, SyncCustomerResponse> handler = scope.ServiceProvider
            .GetRequiredService<ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>>();

        Result<SyncCustomerResponse> result = await handler.Handle(
            new SyncCustomerCommand(Guid.NewGuid(), CustomerSyncEventType.Created), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Synced.ShouldBeFalse();
    }

    private async Task<CustomerSearchResponseDto> SearchAsync(Guid tenantId, string searchTerm)
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            $"customers/search-v6?tenantId={tenantId}&searchTerm={searchTerm}");
        response.EnsureSuccessStatusCode();

        CustomerSearchResponseDto? searchResponse =
            await response.Content.ReadFromJsonAsync<CustomerSearchResponseDto>();

        searchResponse.ShouldNotBeNull();
        return searchResponse;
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

        return customerId;
    }
}
