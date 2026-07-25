using Application.Abstractions.Messaging;

namespace Application.Customers.ReconcileSearchSnapshot;

public sealed record ReconcileSearchSnapshotCommand(int BatchSize)
    : ICommand<ReconcileSearchSnapshotResponse>;

public sealed record ReconcileSearchSnapshotResponse(
    int CustomersCount,
    int SnapshotCount,
    int Added,
    int Removed);
