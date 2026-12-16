using Time2Pay.Shared.Enums;

namespace Time2Pay.DTO.WorkDays;

public interface IWorkDayModel
{
    DateOnly Date { get; }
    DayType DayType { get; }
    TimeOnly? StartedAt { get; }
    TimeOnly? EndedAt { get; }
    int BreakMinutes { get; }
    string? Comment { get; }
}
