using FluentValidation;
using Time2Pay.DTO.Payments;
using Time2Pay.Shared;

namespace Time2Pay.BLL.Validators.Payments;

// TODO TEST IT ALL
public abstract class PaymentValidatorBase<TModel> : AbstractValidator<TModel>
    where TModel : IPaymentModel
{
    protected PaymentValidatorBase()
    {
        RuleFor(model => model.Amount)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage(Constants.AmountPositiveMessage)
            .LessThanOrEqualTo(10_000_000)
            .WithMessage(Constants.AmountMaxMessage)
            .PrecisionScale(12, 2, true)
            .WithMessage(Constants.AmountScaleMessage);

        RuleFor(model => model.Currency)
            .IsInEnum()
            .WithMessage(Constants.CurrencyUnknownMessage)
            .NotEmpty()
            .WithMessage(Constants.CurrencyRequiredMessage);

        RuleFor(model => model.PaymentMethod)
            .IsInEnum()
            .WithMessage(Constants.PaymentMethodUnknownMessage)
            .NotEmpty()
            .WithMessage(Constants.PaymentMethodRequiredMessage);

        RuleFor(payment => payment.Period)
            .ValidPeriod();

        RuleFor(model => model.PaidDate)
            .GreaterThan(model => model.Period.End);
    }
}
