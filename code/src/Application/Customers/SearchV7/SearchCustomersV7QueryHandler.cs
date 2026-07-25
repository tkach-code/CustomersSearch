using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.SearchV7;

internal sealed class SearchCustomersV7QueryHandler(IApplicationDbContext context, ICustomerCache cache)
    : IQueryHandler<SearchCustomersV7Query, CustomerSearchResponse>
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
          AND "SearchText" LIKE lower({1}) ESCAPE '\'
        ORDER BY "CreatedDate" DESC
        """;

    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV7Query query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            return Result.Failure<CustomerSearchResponse>(CustomerErrors.SearchTermRequired());
        }

        CustomerSearchResponse? response = await cache.GetOrCreateSearchAsync(
            query.TenantId,
            query.SearchTerm,
            async token =>
            {
                string searchPattern = ToContainsPattern(query.SearchTerm);

                List<CustomerSearchResult> results = await context.Database
                    .SqlQueryRaw<CustomerSearchResult>(Sql, query.TenantId, searchPattern)
                    .ToListAsync(token);

                return new CustomerSearchResponse
                {
                    Result = results,
                    Count = results.Count
                };
            },
            cancellationToken);

        return response!;
    }

    private static string ToContainsPattern(string searchTerm) =>
        $"%{searchTerm.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
}
