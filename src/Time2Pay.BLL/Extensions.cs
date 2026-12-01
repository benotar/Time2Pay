using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.DTO.Common;
using Time2Pay.Shared;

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
}
