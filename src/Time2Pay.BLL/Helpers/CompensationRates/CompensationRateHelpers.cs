using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Time2Pay.DAL.Entities;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DAL.Utils;
using Time2Pay.DTO.CompensationRates;

namespace Time2Pay.BLL.Helpers.CompensationRates;

public static class CompensationRateHelpers
{
    private static readonly Expression<Func<CompensationRate, CompensationRateModel>> CompensationRateExpression = entity =>
        new CompensationRateModel
        {
            Id = entity.Id,
            EmploymentId = entity.EmploymentId,
            RateType = entity.RateType,
            Amount = entity.Amount,
            Currency = entity.Currency,
            Period = entity.Period,
            CreatedAtUtc = entity.CreatedAtUtc,
            LastModifiedAtUtc = entity.LastModifiedAtUtc
        };

    private static readonly Func<CompensationRate, CompensationRateModel> CompensationRateFunc =
        CompensationRateExpression.Compile();

    public static Expression<Func<CompensationRate, CompensationRateModel>> ProjectToModel()
    {
        return CompensationRateExpression;
    }

    public static Action<UpdateSettersBuilder<CompensationRate>> ProjectToSetters(UpdateCompensationRateModel model,
        IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        return settersBuilder => settersBuilder
            .SetProperty(rate => rate.RateType, model.RateType)
            .SetProperty(rate => rate.Amount, model.Amount)
            .SetProperty(rate => rate.Currency, model.Currency)
            .SetProperty(rate => rate.Period, model.Period)
            .SetProperty(rate => rate.LastModifiedAtUtc, dateTimeOffsetProvider.UtcNow);
    }

    public static CompensationRateModel ToModel(this CompensationRate entity)
    {
        return CompensationRateFunc(entity);
    }

    public static CompensationRate ToEntity(this CreateCompensationRateModel model, string employmentId)
    {
        return new CompensationRate
        {
            Id = IdGenerator.PrefixId<CompensationRate>(),
            EmploymentId = employmentId,
            RateType = model.RateType,
            Amount = model.Amount,
            Currency = model.Currency,
            Period = model.Period
        };
    }
}
