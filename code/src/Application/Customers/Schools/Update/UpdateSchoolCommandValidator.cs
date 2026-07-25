using FluentValidation;

namespace Application.Customers.Schools.Update;

public class UpdateSchoolCommandValidator : AbstractValidator<UpdateSchoolCommand>
{
    public UpdateSchoolCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.TenantId).NotEmpty();
        RuleFor(c => c.Status).NotEmpty().MaximumLength(25);
        RuleFor(c => c.Name).NotEmpty().MaximumLength(200);
        RuleFor(c => c.StudentsNumber).GreaterThanOrEqualTo(0);
        RuleFor(c => c.Country).NotEmpty().MaximumLength(3);
        RuleFor(c => c.City).NotEmpty().MaximumLength(100);
        RuleFor(c => c.FoundedYear).GreaterThan(0);
        RuleFor(c => c.AccreditationStatus).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Website).MaximumLength(200);
    }
}
