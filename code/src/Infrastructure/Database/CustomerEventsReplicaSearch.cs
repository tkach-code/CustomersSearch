using Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

internal sealed class CustomerEventsReplicaSearch(ReplicaDbContext replicaDbContext) : ICustomerEventsReplica
{
    private const string Sql = """
        SELECT
            CASE "Type"
                WHEN 'Person' THEN 0
                WHEN 'Company' THEN 1
                WHEN 'School' THEN 2
                WHEN 'Government' THEN 3
                ELSE -1
            END AS "type",
            "CustomerId" AS "customer_id",
            "Name" AS "name",
            COALESCE("TradingName", '') AS "trading_name",
            "CreatedAt" AS "created_date",
            "TenantId" AS "tenant_id"
        FROM "CustomerEvents"
        WHERE "TenantId" = {0}
          AND "IsDeleted" = false
          AND "Type" IN ('Person', 'School', 'Company', 'Government')
          AND "SearchText" LIKE lower({1}) ESCAPE '\'
        ORDER BY "CreatedAt" DESC
        """;

    public async Task<IReadOnlyList<CustomerEventsReplicaSearchResult>> SearchAsync(
        Guid tenantId,
        string searchPattern,
        CancellationToken cancellationToken = default)
    {
        return await replicaDbContext.Database
            .SqlQueryRaw<CustomerEventsReplicaSearchResult>(Sql, tenantId, searchPattern)
            .ToListAsync(cancellationToken);
    }

    public async Task<int?> CountAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(replicaDbContext.Database.GetConnectionString()))
        {
            return null;
        }

        try
        {
            return await replicaDbContext.Database
                .SqlQueryRaw<int>("""SELECT COUNT(*)::int AS "Value" FROM "CustomerEvents" """)
                .SingleAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }
}
