using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.CompensationRates;

public interface ICompensationRateModel
{
    RateType RateType { get; }
    decimal Amount { get; }
    Currency Currency { get; }
    DateRange Period { get; }
}
