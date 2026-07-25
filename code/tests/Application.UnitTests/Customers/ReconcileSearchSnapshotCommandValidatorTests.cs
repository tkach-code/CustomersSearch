using Application.Customers.ReconcileSearchSnapshot;
using FluentValidation.TestHelper;

namespace Application.UnitTests.Customers;

public sealed class ReconcileSearchSnapshotCommandValidatorTests
{
    private readonly ReconcileSearchSnapshotCommandValidator _validator = new();

    [Fact]
    public void Validator_Should_HaveError_WhenBatchSizeIsZero()
    {
        var command = new ReconcileSearchSnapshotCommand(0);

        TestValidationResult<ReconcileSearchSnapshotCommand> result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.BatchSize);
    }

    [Fact]
    public void Validator_Should_HaveError_WhenBatchSizeIsNegative()
    {
        var command = new ReconcileSearchSnapshotCommand(-1);

        TestValidationResult<ReconcileSearchSnapshotCommand> result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.BatchSize);
    }

    [Fact]
    public void Validator_Should_NotHaveErrors_WhenBatchSizeIsPositive()
    {
        var command = new ReconcileSearchSnapshotCommand(200);

        TestValidationResult<ReconcileSearchSnapshotCommand> result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
