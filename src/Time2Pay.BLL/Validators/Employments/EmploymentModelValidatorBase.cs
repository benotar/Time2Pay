using FluentValidation;
using Time2Pay.DTO.Employments;
using Time2Pay.Shared;

namespace Time2Pay.BLL.Validators.Employments;

public abstract class EmploymentModelValidatorBase<TModel> : AbstractValidator<TModel>
    where TModel : IEmploymentModel
{
    protected EmploymentModelValidatorBase()
    {
        RuleFor(model => model.Name)
            .NotEmpty()
            .MinimumLength(Constants.NameMinLength)
            .MaximumLength(Constants.NameMaxLength);

        RuleFor(model => model.Description)
            .MaximumLength(Constants.DescriptionMaxLength);

        RuleFor(model => model.Period)
            .NotEmpty();

        RuleFor(model => model.Period.Start)
            .NotEmpty();

        RuleFor(model => model.Period.End)
            .GreaterThanOrEqualTo(model => model.Period.Start);
    }
}
