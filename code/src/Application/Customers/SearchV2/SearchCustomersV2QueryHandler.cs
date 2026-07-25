using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.SearchV2;

internal sealed class SearchCustomersV2QueryHandler(IApplicationDbContext context)
    : IQueryHandler<SearchCustomersV2Query, CustomerSearchResponse>
{
    private const string Sql = """
        SELECT
            0 AS "type",
            c."Id" AS "customer_id",
            COALESCE(p."FirstName", '') || ' ' || COALESCE(p."LastName", '') AS "name",
            '' AS "trading_name",
            c."Created" AS "created_date",
            c."TenantId" AS "tenant_id"
        FROM "Customers" AS c
        LEFT JOIN "PersonDetails" AS p ON c."Id" = p."CustomerId"
        WHERE c."Type" = 'Person'
          AND c."TenantId" = {0}
          AND EXISTS (
              SELECT 1
              FROM "PersonDetails" AS p_match
              WHERE p_match."CustomerId" = c."Id"
                AND (COALESCE(p_match."FirstName", '') || ' ' || COALESCE(p_match."LastName", '')) ILIKE {1} ESCAPE '\'
          )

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
          AND e."Name" ILIKE {1} ESCAPE '\'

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
          AND (
                l."RegisteredName" ILIKE {1} ESCAPE '\'
                OR COALESCE(l."TradingName", '') ILIKE {1} ESCAPE '\'
              )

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
          AND (
                g."Name" ILIKE {1} ESCAPE '\'
                OR g."Department" ILIKE {1} ESCAPE '\'
              )
        """;

    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV2Query query,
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
