using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Time2Pay.BLL.Errors;
using Time2Pay.BLL.Utils;
using Time2Pay.DAL.Entities;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DAL.Utils;
using Time2Pay.DTO.Payments;

namespace Time2Pay.BLL.Helpers.Payments;

public static class PaymentHelpers
{
    private static readonly Expression<Func<Payment, PaymentModel>> PaymentExpression = entity =>
        new PaymentModel
        {
            Id = entity.Id,
            EmploymentId = entity.EmploymentId,
            Amount = entity.Amount,
            Currency = entity.Currency,
            PaymentMethod = entity.PaymentMethod,
            PaidDate = entity.PaidDate,
            Period = entity.Period,
            Comment = entity.Comment,
            CreatedAtUtc = entity.CreatedAtUtc,
            LastModifiedAtUtc = entity.LastModifiedAtUtc
        };

    private static readonly Func<Payment, PaymentModel> PaymentFunc = PaymentExpression.Compile();

    public static Expression<Func<Payment, PaymentModel>> ProjectToModel()
    {
        return PaymentExpression;
    }

    public static Action<UpdateSettersBuilder<Payment>> ProjectToSetters(UpdatePaymentModel model,
        IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        return settersBuilder => settersBuilder
            .SetProperty(payment => payment.Amount, model.Amount)
            .SetProperty(payment => payment.Currency, model.Currency)
            .SetProperty(payment => payment.PaymentMethod, model.PaymentMethod)
            .SetProperty(payment => payment.PaidDate, model.PaidDate)
            .SetProperty(payment => payment.Period, model.Period)
            .SetProperty(payment => payment.LastModifiedAtUtc, dateTimeOffsetProvider.UtcNow);
    }

    public static PaymentModel ToModel(this Payment entity)
    {
        return PaymentFunc(entity);
    }

    public static Payment ToEntity(this CreatePaymentModel model, string employmentId)
    {
        return new Payment
        {
            Id = IdGenerator.PrefixId<Payment>(),
            EmploymentId = employmentId,
            Amount = model.Amount,
            Currency = model.Currency,
            PaymentMethod = model.PaymentMethod,
            PaidDate = model.PaidDate,
            Period = model.Period,
            Comment = model.Comment
        };
    }

    public static Error NotFoundError(string id)
    {
        return CommonErrors.NotFound(id, nameof(Payment));
    }
}
