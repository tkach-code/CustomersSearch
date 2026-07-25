using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.SearchV3;

internal sealed class SearchCustomersV3QueryHandler(IApplicationDbContext context)
    : IQueryHandler<SearchCustomersV3Query, CustomerSearchResponse>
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
            "CreatedDate" AS "created_date",
            "TenantId" AS "tenant_id"
        FROM "CustomerSearch"
        WHERE "TenantId" = {0}
          AND "Type" IN ('Person', 'School', 'Company', 'Government')
          AND (
                "Name" LIKE {1} ESCAPE '\'
                OR COALESCE("TradingName", '') LIKE {1} ESCAPE '\'
                OR "SearchText" LIKE lower({1}) ESCAPE '\'
              )
        ORDER BY "CreatedDate" DESC
        """;

    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV3Query query,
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
