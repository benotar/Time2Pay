using System.Linq.Expressions;
using Time2Pay.DAL.Entities;
using Time2Pay.DAL.Utils;
using Time2Pay.DTO.WorkDays;

namespace Time2Pay.BLL.Mapping.WorkDays;

public static class WorkDayHelpers
{
    private static readonly Expression<Func<WorkDay, WorkDayModel>> Expression = entity => new WorkDayModel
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

    private static readonly Func<WorkDay, WorkDayModel> Func = Expression.Compile();

    public static Expression<Func<WorkDay, WorkDayModel>> ProjectToModel()
    {
        return Expression;
    }

    public static WorkDayModel ToModel(this WorkDay entity)
    {
        return Func(entity);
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
}
