using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.SearchV5;

internal sealed class SearchCustomersV5QueryHandler(IApplicationDbContext context)
    : IQueryHandler<SearchCustomersV5Query, CustomerSearchResponse>
{
    private static readonly char[] TsQuerySpecialCharacters = ['&', '|', '!', '(', ')', ':', '*', '\''];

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
          AND "SearchVector" @@ to_tsquery('simple', {1})
        ORDER BY "CreatedDate" DESC
        """;

    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV5Query query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            return Result.Failure<CustomerSearchResponse>(CustomerErrors.SearchTermRequired());
        }

        string? tsQuery = ToPrefixTsQuery(query.SearchTerm);

        if (tsQuery is null)
        {
            return new CustomerSearchResponse { Result = [], Count = 0 };
        }

        List<CustomerSearchResult> results = await context.Database
            .SqlQueryRaw<CustomerSearchResult>(Sql, query.TenantId, tsQuery)
            .ToListAsync(cancellationToken);

        return new CustomerSearchResponse
        {
            Result = results,
            Count = results.Count
        };
    }

    private static string? ToPrefixTsQuery(string searchTerm)
    {
        string[] words = searchTerm
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new string(word.Where(c => Array.IndexOf(TsQuerySpecialCharacters, c) < 0).ToArray()))
            .Where(word => word.Length > 0)
            .ToArray();

        return words.Length == 0 ? null : string.Join(" & ", words.Select(word => $"{word}:*"));
    }
}
