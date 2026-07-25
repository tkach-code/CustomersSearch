using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.ReconcileSearchSnapshot;

internal sealed class ReconcileSearchSnapshotCommandHandler(
    IApplicationDbContext context,
    ICustomerSearchReadModel readModel)
    : ICommandHandler<ReconcileSearchSnapshotCommand, ReconcileSearchSnapshotResponse>
{
    private const string MissingFromSnapshotSql = """
        SELECT c."Id" AS "Value"
        FROM "Customers" AS c
        WHERE NOT EXISTS (SELECT 1 FROM "CustomerSearch" AS cs WHERE cs."CustomerId" = c."Id")
        LIMIT {0}
        """;

    private const string OrphanedInSnapshotSql = """
        SELECT cs."CustomerId" AS "Value"
        FROM "CustomerSearch" AS cs
        WHERE NOT EXISTS (SELECT 1 FROM "Customers" AS c WHERE c."Id" = cs."CustomerId")
        LIMIT {0}
        """;

    public async Task<Result<ReconcileSearchSnapshotResponse>> Handle(
        ReconcileSearchSnapshotCommand command,
        CancellationToken cancellationToken)
    {
        int customersCount = await context.Customers.CountAsync(cancellationToken);
        int snapshotCount = await readModel.CountAsync(cancellationToken);

        List<Guid> missingFromSnapshot = await context.Database
            .SqlQueryRaw<Guid>(MissingFromSnapshotSql, command.BatchSize)
            .ToListAsync(cancellationToken);

        int added = 0;
        foreach (Guid customerId in missingFromSnapshot)
        {
            CustomerSyncInfo? info = await readModel.UpsertCustomerAsync(customerId, cancellationToken);

            if (info is not null)
            {
                added++;
            }
        }

        List<Guid> orphanedInSnapshot = await context.Database
            .SqlQueryRaw<Guid>(OrphanedInSnapshotSql, command.BatchSize)
            .ToListAsync(cancellationToken);

        foreach (Guid customerId in orphanedInSnapshot)
        {
            await readModel.DeleteCustomerAsync(customerId, cancellationToken);
        }

        return new ReconcileSearchSnapshotResponse(customersCount, snapshotCount, added, orphanedInSnapshot.Count);
    }
}
