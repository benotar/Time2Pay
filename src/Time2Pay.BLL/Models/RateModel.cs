using Time2Pay.Shared.Enums;

namespace Time2Pay.BLL.Models;

public sealed record RateModel(decimal Amount, Currency Currency, RateType RateType);
