using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.SearchV1;

internal sealed class SearchCustomersV1QueryHandler(IApplicationDbContext context)
    : IQueryHandler<SearchCustomersV1Query, CustomerSearchResponse>
{
    private const string Sql = """
        SELECT
            u0."Type" AS "type",
            u0."CustomerId" AS "customer_id",
            u0."Name" AS "name",
            u0."TradingName" AS "trading_name",
            u0."CreatedDate" AS "created_date",
            u0."TenantId" AS "tenant_id"
        FROM (
            SELECT
                0 AS "Type",
                c."Id" AS "CustomerId",
                COALESCE(p."FirstName", '') || ' ' || COALESCE(p."LastName", '') AS "Name",
                '' AS "TradingName",
                c."Created" AS "CreatedDate",
                c."TenantId"
            FROM "Customers" AS c
            LEFT JOIN "PersonDetails" AS p ON c."Id" = p."CustomerId"
            WHERE c."Type" = 'Person'
              AND c."TenantId" = {0}

            UNION ALL

            SELECT
                2 AS "Type",
                c0."Id" AS "CustomerId",
                e."Name",
                '' AS "TradingName",
                c0."Created" AS "CreatedDate",
                c0."TenantId"
            FROM "Customers" AS c0
            LEFT JOIN "SchoolDetails" AS e ON c0."Id" = e."CustomerId"
            WHERE c0."Type" = 'School'
              AND c0."TenantId" = {0}

            UNION ALL

            SELECT
                1 AS "Type",
                c1."Id" AS "CustomerId",
                l."RegisteredName" AS "Name",
                l."TradingName",
                c1."Created" AS "CreatedDate",
                c1."TenantId"
            FROM "Customers" AS c1
            LEFT JOIN "CompanyDetails" AS l ON c1."Id" = l."CustomerId"
            WHERE c1."Type" = 'Company'
              AND c1."TenantId" = {0}

            UNION ALL

            SELECT
                3 AS "Type",
                c2."Id" AS "CustomerId",
                g."Name",
                g."Department" AS "TradingName",
                c2."Created" AS "CreatedDate",
                c2."TenantId"
            FROM "Customers" AS c2
            LEFT JOIN "GovernmentDetails" AS g ON c2."Id" = g."CustomerId"
            WHERE c2."Type" = 'Government'
              AND c2."TenantId" = {0}
        ) AS u0
        WHERE u0."Name" ILIKE {1} ESCAPE '\'
           OR COALESCE(u0."TradingName", '') ILIKE {1} ESCAPE '\'
        """;

    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV1Query query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            return Result.Failure<CustomerSearchResponse>(CustomerErrors.SearchTermRequired());
        }

        string searchPattern = ToContainsPattern(query.SearchTerm);

        List<CustomerSearchResult> results = await context.Database
            .SqlQueryRaw<CustomerSearchResult>(Sql, query.TenantId, searchPattern)
            .ToListAsync(cancellationToken);

        return new CustomerSearchResponse
        {
            Result = results,
            Count = results.Count
        };
    }

    private static string ToContainsPattern(string searchTerm) =>
        $"%{searchTerm.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
}
