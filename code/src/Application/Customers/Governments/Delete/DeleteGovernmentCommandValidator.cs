using FluentValidation;

namespace Application.Customers.Governments.Delete;

internal sealed class DeleteGovernmentCommandValidator : AbstractValidator<DeleteGovernmentCommand>
{
    public DeleteGovernmentCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.TenantId).NotEmpty();
    }
}
