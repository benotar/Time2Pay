namespace Time2Pay.Shared.ValueObjects;

public sealed record OpenDateRange(DateOnly Start, DateOnly? End) : IDateRange;
