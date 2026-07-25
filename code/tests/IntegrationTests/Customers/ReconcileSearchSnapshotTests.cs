using Application.Abstractions.Messaging;
using Application.Customers.ReconcileSearchSnapshot;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel;

namespace IntegrationTests.Customers;

public sealed class ReconcileSearchSnapshotTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private const int BatchSize = 10_000;

    [Fact]
    public async Task Handle_Should_AddMissingCustomer_AndRemoveOrphanedRow()
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        Guid missingCustomerId = await SeedPersonCustomerWithoutSnapshotRowAsync(dbContext, "Missing", "Customer");
        Guid orphanedCustomerId = await SeedOrphanedSnapshotRowAsync(dbContext);

        ICommandHandler<ReconcileSearchSnapshotCommand, ReconcileSearchSnapshotResponse> handler = scope.ServiceProvider
            .GetRequiredService<ICommandHandler<ReconcileSearchSnapshotCommand, ReconcileSearchSnapshotResponse>>();

        Result<ReconcileSearchSnapshotResponse> result =
            await handler.Handle(new ReconcileSearchSnapshotCommand(BatchSize), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        int snapshotRowsForMissingCustomer = await CountSnapshotRowsAsync(dbContext, missingCustomerId);
        snapshotRowsForMissingCustomer.ShouldBe(1);

        int snapshotRowsForOrphan = await CountSnapshotRowsAsync(dbContext, orphanedCustomerId);
        snapshotRowsForOrphan.ShouldBe(0);
    }

    private static async Task<int> CountSnapshotRowsAsync(ApplicationDbContext dbContext, Guid customerId)
    {
        return await dbContext.Database
            .SqlQueryRaw<int>(
                """SELECT COUNT(*)::int AS "Value" FROM "CustomerSearch" WHERE "CustomerId" = {0}""",
                customerId)
            .SingleAsync();
    }

    private static async Task<Guid> SeedPersonCustomerWithoutSnapshotRowAsync(
        ApplicationDbContext dbContext,
        string firstName,
        string lastName)
    {
        var customerId = Guid.NewGuid();

        await dbContext.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "Customers" ("Id", "Created", "TenantId", "Status", "Type")
            VALUES ({0}, now(), {1}, 'Active', 'Person')
            """,
            customerId, Guid.NewGuid());

        await dbContext.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "PersonDetails" ("CustomerId", "FirstName", "LastName")
            VALUES ({0}, {1}, {2})
            """,
            customerId, firstName, lastName);

        return customerId;
    }

    private static async Task<Guid> SeedOrphanedSnapshotRowAsync(ApplicationDbContext dbContext)
    {
        var customerId = Guid.NewGuid();

        await dbContext.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO "CustomerSearch"
                ("CustomerId", "TenantId", "Type", "Name", "TradingName", "CreatedDate", "SearchText")
            VALUES ({0}, {1}, 'Person', 'Orphaned Row', '', now(), 'orphaned row')
            """,
            customerId, Guid.NewGuid());

        return customerId;
    }
}
