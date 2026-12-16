using Time2Pay.Shared.Enums;

namespace Time2Pay.DTO.WorkDays;

public sealed record CreateWorkDayModel : IWorkDayModel
{
    public required DateOnly Date { get; init; }
    public required DayType DayType { get; init; }
    public required int BreakMinutes { get; init; }
    public TimeOnly? StartedAt { get; init; }
    public TimeOnly? EndedAt { get; init; }
    public string? Comment { get; init; }
}
