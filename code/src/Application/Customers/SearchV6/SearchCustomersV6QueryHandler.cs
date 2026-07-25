using Application.Abstractions.Messaging;
using Application.Abstractions.Search;
using Domain.Customers;
using SharedKernel;

namespace Application.Customers.SearchV6;

internal sealed class SearchCustomersV6QueryHandler(ICustomerSearchIndex index)
    : IQueryHandler<SearchCustomersV6Query, CustomerSearchResponse>
{
    public async Task<Result<CustomerSearchResponse>> Handle(
        SearchCustomersV6Query query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            return Result.Failure<CustomerSearchResponse>(CustomerErrors.SearchTermRequired());
        }

        IReadOnlyList<CustomerSearchIndexResult> results =
            await index.SearchAsync(query.TenantId, query.SearchTerm, cancellationToken);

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
}
