using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Time2Pay.DAL.Entities;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DAL.Utils;
using Time2Pay.DTO.Employments;

namespace Time2Pay.BLL.Helpers.Employments;

public static class EmploymentHelpers
{
    private static readonly Expression<Func<Employment, EmploymentModel>> EmploymentExpression = employment => new EmploymentModel
    {
        Id = employment.Id,
        UserId = employment.UserId,
        Name = employment.Name,
        Description = employment.Description,
        Period = employment.Period,
        CreatedAtUtc = employment.CreatedAtUtc,
        LastModifiedAtUtc = employment.LastModifiedAtUtc
    };

    private static readonly Expression<Func<Employment, bool, EmploymentValueCheck>> CheckExpression = (employment, value) =>
        new EmploymentValueCheck
        {
            EmployeeId = employment.UserId,
            Value = value
        };

    private static readonly Func<Employment, EmploymentModel> EmploymentFunc = EmploymentExpression.Compile();

    public static Expression<Func<Employment, EmploymentModel>> ProjectToModel()
    {
        return EmploymentExpression;
    }

    public static Expression<Func<Employment, EmploymentValueCheck>> ProjectToCheckValue(Expression<Func<Employment, bool>> check)
    {
        var parameter = CheckExpression.Parameters[0];

        var value = ReplacingExpressionVisitor.Replace(check.Parameters[0], parameter, check.Body);

        var body = ReplacingExpressionVisitor.Replace(CheckExpression.Parameters[1], value, CheckExpression.Body);

        return Expression.Lambda<Func<Employment, EmploymentValueCheck>>(body, parameter);
    }

    public static Action<UpdateSettersBuilder<Employment>> ProjectToUpdate(UpdateEmploymentModel model,
        IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        return settersBuilder => settersBuilder.SetProperty(employment => employment.Name, model.Name)
            .SetProperty(employment => employment.Description, model.Description)
            .SetProperty(employment => employment.Period, model.Period)
            .SetProperty(employment => employment.LastModifiedAtUtc, dateTimeOffsetProvider.UtcNow);
    }

    public static Action<UpdateSettersBuilder<Employment>> ProjectToDelete(IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        return settersBuilder => settersBuilder.SetProperty(employment => employment.IsDeleted, true)
            .SetProperty(employment => employment.DeletedAtUtc, dateTimeOffsetProvider.UtcNow);
    }

    public static EmploymentModel ToModel(this Employment entity)
    {
        return EmploymentFunc(entity);
    }

    public static Employment ToEntity(this CreateEmploymentModel model, string userId)
    {
        return new Employment
        {
            Id = IdGenerator.PrefixId<Employment>(),
            UserId = userId,
            Name = model.Name,
            Description = model.Description,
            Period = model.Period
        };
    }

    extension(IQueryable<Employment> query)
    {
        public IQueryable<Employment> ByUserId(string userId)
        {
            return query.Where(employment => employment.UserId == userId);
        }

        public IQueryable<Employment> ByNotDeleted()
        {
            return query.Where(employment => !employment.IsDeleted);
        }
    }

    extension<T>(IQueryable<T> query) where T : class, IEmploymentScoped
    {
        public IQueryable<T> ByEmploymentId(string employmentId)
        {
            return query.Where(prop => prop.Employment.Id == employmentId);
        }

        public IQueryable<T> ByUserId(string userId)
        {
            return query.Where(prop => prop.Employment.UserId == userId);
        }
    }
}
