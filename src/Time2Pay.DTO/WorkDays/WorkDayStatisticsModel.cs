using Time2Pay.Shared.Enums;

namespace Time2Pay.DTO.WorkDays;

public sealed record WorkDayStatisticsModel
{
    public int WorkedDays { get; set; }
    public int WorkedHours { get; set; }
    public ICollection<DateOnly> DaysWithoutRate { get; } = [];
    public Dictionary<Currency, decimal> Salary { get; } = [];
    public SalaryType SalaryType { get; set; }
}
