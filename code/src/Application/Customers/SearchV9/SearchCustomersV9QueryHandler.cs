using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using SharedKernel;

namespace Application.Customers.SearchV9;

internal sealed class SearchCustomersV9QueryHandler(ICustomerEventsReplica replica)
    : IQueryHandler<SearchCustomersV9Query, CustomerSearchResponse>
{
    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV9Query query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            return Result.Failure<CustomerSearchResponse>(CustomerErrors.SearchTermRequired());
        }

        string searchPattern = ToContainsPattern(query.SearchTerm);

        IReadOnlyList<CustomerEventsReplicaSearchResult> results =
            await replica.SearchAsync(query.TenantId, searchPattern, cancellationToken);

        var mapped = results
            .Select(r => new CustomerSearchResult
            {
                Type = r.Type,
                CustomerId = r.CustomerId,
                Name = r.Name,
                TradingName = r.TradingName,
                CreatedDate = r.CreatedDate,
                TenantId = r.TenantId
            })
            .ToList();

        return new CustomerSearchResponse
        {
            Result = mapped,
            Count = mapped.Count
        };
    }

    private static string ToContainsPattern(string searchTerm) =>
        $"%{searchTerm.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
}
