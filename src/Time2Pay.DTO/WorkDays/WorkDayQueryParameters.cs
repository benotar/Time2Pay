using Time2Pay.DTO.Common;

namespace Time2Pay.DTO.WorkDays;

public class WorkDayQueryParameters : IQueryParameters
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public string? Search { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
