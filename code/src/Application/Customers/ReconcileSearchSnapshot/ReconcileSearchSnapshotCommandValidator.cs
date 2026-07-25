using FluentValidation;

namespace Application.Customers.ReconcileSearchSnapshot;

internal sealed class ReconcileSearchSnapshotCommandValidator : AbstractValidator<ReconcileSearchSnapshotCommand>
{
    public ReconcileSearchSnapshotCommandValidator()
    {
        RuleFor(c => c.BatchSize).GreaterThan(0);
    }
}
