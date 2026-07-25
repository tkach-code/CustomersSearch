using Application.Abstractions.Data;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Database;

internal sealed class CustomerSearchReadModel(ApplicationDbContext dbContext, IConfiguration configuration)
    : ICustomerSearchReadModel
{
    private const int DefaultCommandTimeoutSeconds = 600;

    private const string UpsertCustomerSql = """
        WITH source_data AS (
            SELECT
                c."Id" AS "CustomerId",
                c."TenantId",
                c."Type",
                COALESCE(p."FirstName", '') || ' ' || COALESCE(p."LastName", '') AS "Name",
                ''::varchar(200) AS "TradingName",
                c."Created" AS "CreatedDate"
            FROM "Customers" AS c
            LEFT JOIN "PersonDetails" AS p ON p."CustomerId" = c."Id"
            WHERE c."Type" = 'Person' AND c."Id" = {0}

            UNION ALL

            SELECT
                c."Id",
                c."TenantId",
                c."Type",
                e."Name",
                ''::varchar(200),
                c."Created"
            FROM "Customers" AS c
            LEFT JOIN "SchoolDetails" AS e ON e."CustomerId" = c."Id"
            WHERE c."Type" = 'School' AND c."Id" = {0}

            UNION ALL

            SELECT
                c."Id",
                c."TenantId",
                c."Type",
                l."RegisteredName",
                l."TradingName",
                c."Created"
            FROM "Customers" AS c
            LEFT JOIN "CompanyDetails" AS l ON l."CustomerId" = c."Id"
            WHERE c."Type" = 'Company' AND c."Id" = {0}

            UNION ALL

            SELECT
                c."Id",
                c."TenantId",
                c."Type",
                g."Name",
                g."Department",
                c."Created"
            FROM "Customers" AS c
            LEFT JOIN "GovernmentDetails" AS g ON g."CustomerId" = c."Id"
            WHERE c."Type" = 'Government' AND c."Id" = {0}
        )
        INSERT INTO "CustomerSearch" (
            "CustomerId", "TenantId", "Type", "Name", "TradingName",
            "CreatedDate", "SearchText", "LastSyncedUtc"
        )
        SELECT
            sd."CustomerId",
            sd."TenantId",
            sd."Type",
            btrim(COALESCE(sd."Name", '')) AS "Name",
            NULLIF(btrim(COALESCE(sd."TradingName", '')), '') AS "TradingName",
            sd."CreatedDate",
            lower(btrim(COALESCE(sd."Name", '') || ' ' || COALESCE(sd."TradingName", ''))) AS "SearchText",
            (now() AT TIME ZONE 'utc')
        FROM source_data AS sd
        ON CONFLICT ("CustomerId") DO UPDATE SET
            "TenantId" = EXCLUDED."TenantId",
            "Type" = EXCLUDED."Type",
            "Name" = EXCLUDED."Name",
            "TradingName" = EXCLUDED."TradingName",
            "CreatedDate" = EXCLUDED."CreatedDate",
            "SearchText" = EXCLUDED."SearchText",
            "LastSyncedUtc" = EXCLUDED."LastSyncedUtc"
        RETURNING "TenantId" AS "tenant_id", "Type" AS "type"
        """;

    private const string DeleteCustomerSql = """DELETE FROM "CustomerSearch" WHERE "CustomerId" = {0}""";

    public sealed class CustomerSyncRow
    {
        public Guid TenantId { get; set; }
        public string Type { get; set; }
    }

    public async Task<int> ClearAsync(CancellationToken cancellationToken = default)
    {
        ApplyCommandTimeout();

        return await dbContext.Database.ExecuteSqlRawAsync(
            """DELETE FROM "CustomerSearch";""",
            cancellationToken);
    }

    public async Task<SearchSnapshotLoadResult> LoadAsync(CancellationToken cancellationToken = default)
    {
        ApplyCommandTimeout();

        await DatabaseScriptRunner.ApplySearchReadModelRebuildScriptAsync(dbContext, cancellationToken);

        int total = await CountAsync(cancellationToken);

        return new SearchSnapshotLoadResult(total, total);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Database
            .SqlQueryRaw<int>("""SELECT COUNT(*)::int AS "Value" FROM "CustomerSearch" """)
            .SingleAsync(cancellationToken);
    }

    public async Task<CustomerSyncInfo?> UpsertCustomerAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        List<CustomerSyncRow> rows = await dbContext.Database
            .SqlQueryRaw<CustomerSyncRow>(UpsertCustomerSql, customerId)
            .ToListAsync(cancellationToken);

        CustomerSyncRow? row = rows.SingleOrDefault();

        return row is null ? null : new CustomerSyncInfo(row.TenantId, Enum.Parse<CustomerType>(row.Type));
    }

    public Task DeleteCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return dbContext.Database.ExecuteSqlRawAsync(DeleteCustomerSql, [customerId], cancellationToken);
    }

    private void ApplyCommandTimeout()
    {
        int seconds = configuration.GetValue(
            "Database:ReadModelCommandTimeoutSeconds",
            DefaultCommandTimeoutSeconds);

        dbContext.Database.SetCommandTimeout(seconds);
    }
}
