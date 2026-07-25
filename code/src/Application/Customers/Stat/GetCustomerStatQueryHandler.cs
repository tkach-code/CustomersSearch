using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Search;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Stat;

internal sealed class GetCustomerStatQueryHandler(
    IApplicationDbContext context,
    ICustomerSearchReadModel searchReadModel,
    ICustomerEventsStore customerEventsStore,
    ICustomerEventsReplica customerEventsReplica,
    ICustomerSearchIndex searchIndex)
    : IQueryHandler<GetCustomerStatQuery, CustomerStatResponse>
{
    public async Task<Result<CustomerStatResponse>> Handle(
        GetCustomerStatQuery query,
        CancellationToken cancellationToken)
    {
        Dictionary<CustomerType, int> counts = await context.Customers
            .GroupBy(c => c.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);

        int searchSnapshot = await searchReadModel.CountAsync(cancellationToken);
        int customerEvents = await customerEventsStore.CountAsync(cancellationToken);
        int? customerEventsReplicaCount = await customerEventsReplica.CountAsync(cancellationToken);
        int searchIndexCount = await searchIndex.CountAsync(cancellationToken);

        return new CustomerStatResponse(
            counts.GetValueOrDefault(CustomerType.Person),
            counts.GetValueOrDefault(CustomerType.Company),
            counts.GetValueOrDefault(CustomerType.School),
            counts.GetValueOrDefault(CustomerType.Government),
            searchSnapshot,
            customerEvents,
            customerEventsReplicaCount,
            searchIndexCount);
    }
}
