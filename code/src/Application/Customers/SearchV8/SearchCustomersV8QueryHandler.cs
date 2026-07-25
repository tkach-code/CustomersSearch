using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.SearchV8;

internal sealed class SearchCustomersV8QueryHandler(IApplicationDbContext context)
    : IQueryHandler<SearchCustomersV8Query, CustomerSearchResponse>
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

    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV8Query query,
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
