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
            .WithMessage(Constants.NameRequiredMessage)
            .Length(Constants.NameMinLength, Constants.NameMaxLength)
            .WithMessage(Constants.NameLengthMessage);

        RuleFor(model => model.Description)
            .MaximumLength(Constants.DescriptionMaxLength)
            .WithMessage(Constants.DescriptionMaxLengthMessage);

        RuleFor(model => model.Period)
            .ValidPeriod();
    }
}
