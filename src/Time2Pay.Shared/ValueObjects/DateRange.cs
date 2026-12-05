namespace Time2Pay.Shared.ValueObjects;

public sealed record DateRange
{
    public DateRange(DateOnly start, DateOnly? end)
    {
        Start = start;
        End = end;
    }

    public DateOnly Start { get; }
    public DateOnly? End { get; }
}
