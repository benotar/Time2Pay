using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using Time2Pay.DAL.Entities;
using Time2Pay.DAL.Utils;
using Time2Pay.DTO.Employments;

namespace Time2Pay.BLL.Mapping.Employments;

public static class EmploymentHelpers
{
    private static readonly Expression<Func<Employment, EmploymentModel>> Expression = employment => new EmploymentModel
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

    private static readonly Func<Employment, EmploymentModel> Func = Expression.Compile();

    public static Expression<Func<Employment, EmploymentModel>> ProjectToModel()
    {
        return Expression;
    }

    public static Expression<Func<Employment, EmploymentValueCheck>> ProjectToCheckValue(Expression<Func<Employment, bool>> check)
    {
        var parameter = CheckExpression.Parameters[0];

        var value = ReplacingExpressionVisitor.Replace(check.Parameters[0], parameter, check.Body);

        var body = ReplacingExpressionVisitor.Replace(CheckExpression.Parameters[1], value, CheckExpression.Body);

        return System.Linq.Expressions.Expression.Lambda<Func<Employment, EmploymentValueCheck>>(body, parameter);
    }

    public static EmploymentModel ToModel(this Employment entity)
    {
        return Func(entity);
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

    public static void UpdateFromModel(this Employment employment, UpdateEmploymentModel model)
    {
        employment.Name = model.Name;
        employment.Description = model.Description;
        employment.Period = model.Period;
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
