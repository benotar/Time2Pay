using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.CompensationRates;

public sealed record CreateCompensationRateModel : ICompensationRateModel
{
    public required RateType RateType { get; init; }
    public required decimal Amount { get; init; }
    public required Currency Currency { get; init; }
    public required OpenDateRange Period { get; init; }
}
