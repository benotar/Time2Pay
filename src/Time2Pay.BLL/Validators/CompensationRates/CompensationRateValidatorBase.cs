using FluentValidation;
using Time2Pay.DTO.CompensationRates;
using Time2Pay.Shared;

namespace Time2Pay.BLL.Validators.CompensationRates;

public abstract class CompensationRateValidatorBase<TModel> : AbstractValidator<TModel>
    where TModel : ICompensationRateModel
{
    protected CompensationRateValidatorBase()
    {
        RuleFor(model => model.Amount)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage(Constants.AmountPositiveMessage)
            .LessThanOrEqualTo(10_000_000)
            .WithMessage(Constants.AmountMaxMessage)
            .PrecisionScale(12, 2, true)
            .WithMessage(Constants.AmountScaleMessage);

        RuleFor(model => model.RateType)
            .IsInEnum()
            .WithMessage(Constants.RateTypeUnknownMessage)
            .NotEmpty()
            .WithMessage(Constants.RateTypeRequiredMessage);

        RuleFor(model => model.Currency)
            .IsInEnum()
            .WithMessage(Constants.CurrencyUnknownMessage)
            .NotEmpty()
            .WithMessage(Constants.CurrencyRequiredMessage);

        RuleFor(model => model.Period)
            .ValidPeriod();
    }
}
