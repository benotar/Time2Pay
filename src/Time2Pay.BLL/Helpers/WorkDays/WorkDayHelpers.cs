using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Time2Pay.DAL.Entities;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DAL.Utils;
using Time2Pay.DTO.WorkDays;
using Time2Pay.Shared.Enums;

namespace Time2Pay.BLL.Helpers.WorkDays;

public static class WorkDayHelpers
{
    private static readonly Expression<Func<WorkDay, WorkDayModel>> WorkDayExpression = entity => new WorkDayModel
    {
        Id = entity.Id,
        EmploymentId = entity.EmploymentId,
        Date = entity.Date,
        DayType = entity.DayType,
        StartedAt = entity.StartedAt,
        EndedAt = entity.EndedAt,
        BreakMinutes = entity.BreakMinutes,
        DurationMinutes = entity.DurationMinutes,
        Comment = entity.Comment,
        CreatedAtUtc = entity.CreatedAtUtc,
        LastModifiedAtUtc = entity.LastModifiedAtUtc
    };

    private static readonly Func<WorkDay, WorkDayModel> WorkDayFunc = WorkDayExpression.Compile();

    public static Expression<Func<WorkDay, WorkDayModel>> ProjectToModel()
    {
        return WorkDayExpression;
    }

    public static Action<UpdateSettersBuilder<WorkDay>> ProjectToSetters(UpdateWorkDayModel model,
        IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        return settersBuilder => settersBuilder.SetProperty(day => day.Date, model.Date)
            .SetProperty(day => day.DayType, model.DayType)
            .SetProperty(day => day.BreakMinutes, model.BreakMinutes)
            .SetProperty(day => day.StartedAt, model.StartedAt)
            .SetProperty(day => day.EndedAt, model.EndedAt)
            .SetProperty(day => day.Comment, model.Comment)
            .SetProperty(day => day.LastModifiedAtUtc, dateTimeOffsetProvider.UtcNow);
    }

    public static WorkDayModel ToModel(this WorkDay entity)
    {
        return WorkDayFunc(entity);
    }

    public static WorkDay ToEntity(this CreateWorkDayModel model, string employmentId)
    {
        return new WorkDay
        {
            Id = IdGenerator.PrefixId<WorkDay>(),
            EmploymentId = employmentId,
            Date = model.Date,
            DayType = model.DayType,
            StartedAt = model.StartedAt,
            EndedAt = model.EndedAt,
            BreakMinutes = model.BreakMinutes,
            Comment = model.Comment
        };
    }

    public static void SetSalary(this Currency currency, Dictionary<Currency, decimal> salary, decimal value)
    {
        switch (currency)
        {
            case Currency.Uah:
                salary[Currency.Uah] = salary.GetValueOrDefault(Currency.Uah) + value;
                break;
            case Currency.Usd:
                salary[Currency.Usd] = salary.GetValueOrDefault(Currency.Usd) + value;
                break;
            case Currency.Eur:
                salary[Currency.Eur] = salary.GetValueOrDefault(Currency.Eur) + value;
                break;
            case Currency.None:
            default:
                return;
        }
    }
}
