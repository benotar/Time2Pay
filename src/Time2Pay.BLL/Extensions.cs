using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.DTO.Common;
using Time2Pay.Shared;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.BLL;

public static class Extensions
{
    public static async Task<PaginationResult<T>> CreatePaginationResultAsync<T>(this IQueryable<T> query, int page, int pageSize,
        CancellationToken cancellationToken)
    {
        pageSize = Math.Clamp(pageSize, Constants.MinPageSize, Constants.MaxPageSize);

        page = Math.Clamp(page, Constants.MinPageSize, int.MaxValue / pageSize);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginationResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public static IRuleBuilderOptions<T, TimeOnly?> TimeOnlyWithoutSeconds<T>(this IRuleBuilder<T, TimeOnly?> ruleBuilder)
    {
        return ruleBuilder.Must(time => time is null || time.Value.Ticks % TimeSpan.TicksPerMinute == 0)
            .WithMessage(Constants.NotContainsSecondsMessage);
    }

    public static IRuleBuilderOptions<TDate, TDateRange> ValidPeriod<TDate, TDateRange>(
        this IRuleBuilder<TDate, TDateRange> ruleBuilder)
        where TDateRange : IDateRange
    {
        return ruleBuilder
            .NotEmpty()
            .WithMessage(Constants.PeriodRequiredMessage)
            .ChildRules(period =>
            {
                period.RuleFor(range => range.Start)
                    .GreaterThanOrEqualTo(new DateOnly(1970, 1, 1))
                    .WithMessage(Constants.StartDateMinMessage);

                period.RuleFor(range => range.End)
                    .GreaterThan(range => range.Start)
                    .WithMessage(Constants.EndDateAfterStartDateMessage)
                    .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today).AddYears(2))
                    .WithMessage(Constants.EndDateMaxMessage);
            });
    }
}
