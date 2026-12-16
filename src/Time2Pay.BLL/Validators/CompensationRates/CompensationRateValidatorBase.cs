using FluentValidation;
using Time2Pay.DTO.CompensationRates;

namespace Time2Pay.BLL.Validators.CompensationRates;

public abstract class CompensationRateValidatorBase<TModel> : AbstractValidator<TModel>
    where TModel : ICompensationRateModel
{
    protected CompensationRateValidatorBase()
    {
        RuleFor(model => model.Amount)
            .GreaterThan(0)
            .PrecisionScale(12, 2, true);

        RuleFor(model => model.RateType)
            .IsInEnum()
            .NotEmpty()
            .WithMessage("RateType is required");

        RuleFor(model => model.Currency)
            .IsInEnum()
            .NotEmpty()
            .WithMessage("Currency is required");

        RuleFor(model => model.Period)
            .NotEmpty();

        RuleFor(model => model.Period.Start)
            .NotEmpty();

        RuleFor(model => model.Period.End)
            .GreaterThanOrEqualTo(model => model.Period.Start);
    }
}
