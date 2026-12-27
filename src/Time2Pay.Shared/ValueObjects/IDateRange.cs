namespace Time2Pay.Shared.ValueObjects;

public interface IDateRange
{
    DateOnly Start { get; }
    DateOnly? End { get; }
}
