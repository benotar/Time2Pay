namespace Time2Pay.Shared.ValueObjects;

public sealed record DateRange(DateOnly Start, DateOnly End) : IDateRange
{
    DateOnly? IDateRange.End => End;
}
