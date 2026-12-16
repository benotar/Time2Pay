using Time2Pay.Shared.Enums;

namespace Time2Pay.DTO.WorkDays;

public class WorkDayStatisticsQueryParameters
{
    public SalaryType SalaryType { get; init; }
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
}
