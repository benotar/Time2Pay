using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.CompensationRates;

public sealed record CompensationRateModel
{
    public required string Id { get; init; }
    public required string EmploymentId { get; init; }
    public required RateType RateType { get; init; }
    public required decimal Amount { get; init; }
    public required Currency Currency { get; init; }
    public required OpenDateRange Period { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public required DateTimeOffset? LastModifiedAtUtc { get; init; }
}
