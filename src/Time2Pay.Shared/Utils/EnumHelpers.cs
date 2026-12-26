using Time2Pay.Shared.Enums;

namespace Time2Pay.Shared.Utils;

public static class EnumHelpers
{
    public static string GetCurrencyProperty()
    {
        return GetPropertyName<Currency>();
    }

    public static TEnum[] GetValuesExceptDefault<TEnum>() where TEnum : struct, Enum
    {
        return
        [
            .. Enum.GetValues<TEnum>()
                .Where(value => !value.Equals(default(TEnum)))
        ];
    }

    public static string GetPropertyName<TEnum>() where TEnum : struct, Enum
    {
        return typeof(TEnum).Name switch
        {
            nameof(Currency) => Constants.PropertyCurrency,
            nameof(DayType) => Constants.PropertyDayType,
            nameof(PaymentMethod) => Constants.PropertyPaymentMethod,
            nameof(RateType) => Constants.PropertyRateType,
            nameof(SalaryType) => Constants.PropertySalaryType,
            _ => throw new ArgumentOutOfRangeException(typeof(TEnum).Name)
        };
    }
}
