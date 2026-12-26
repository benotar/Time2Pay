using Time2Pay.Shared.Enums;

namespace Time2Pay.Shared.Utils;

// TODO It's not finished yet
public static class SqlHelpers
{
    public const string SoftDeleteFilter = $"{Constants.PropertyIsDeleted} = false";
    public const string BreakMinutesValid = $"{Constants.PropertyBreakMinutes} >= 0";
    public const string TimesMatchDayType = "times_match_day_type";

    public const string WorkDaysTimesMatchDayTypeConstraint = $"""
                                                               ({Constants.PropertyDayType} = '{nameof(DayType.Work)}' AND {Constants.PropertyStartedAt} IS NOT NULL AND {Constants.PropertyEndedAt} IS NOT NULL) 
                                                               OR ({Constants.PropertyDayType} <> '{nameof(DayType.Work)}' AND {Constants.PropertyStartedAt} IS NULL AND {Constants.PropertyEndedAt} IS NULL)
                                                               """;

    public const string WorkDayShiftTime =
        $"(EXTRACT(EPOCH FROM ({Constants.PropertyEndedAt} - {Constants.PropertyStartedAt})) / 60)";

    public const string DurationMinutesSql = $"{WorkDayShiftTime}::int - {Constants.PropertyBreakMinutes}";

    public const string WorkDaysBreakWithinShift = $"break_within_shift";
    public const string WorkDaysBreakWithinShiftConstraint = $"{Constants.PropertyBreakMinutes} <= {WorkDayShiftTime}";

    public const string BtreeGist = "btree_gist";

    public static string GetTableColumnValid(string tableName, string columnName)
    {
        return GetBaseConstraints(tableName, columnName, Constants.IsValidSnakeCase);
    }

    /// <summary>
    ///     SQL CHECK allows true and NULL, but doesn't false.
    ///     If end_date is null the expression end_date >= start_date returns NULL, not false, and it will be passed to the
    ///     table.
    ///     Explicit rule helps those who are unaware of such behavior.
    /// </summary>
    /// <returns>SQL constraint script</returns>
    public static string GetValidDatePeriodSql(bool isNullableEnd)
    {
        return isNullableEnd
            ? $"{Constants.PropertyEndDate} IS NULL OR {Constants.PropertyEndDate} > {Constants.PropertyStartDate}"
            : $"{Constants.PropertyEndDate} > {Constants.PropertyStartDate}";
    }

    public static string GetValidTimePeriodSql()
    {
        return $"{Constants.PropertyEndedAt} > {Constants.PropertyStartedAt}";
    }

    public static string GetEnumValidSql<TEnum>(string enumColumnName) where TEnum : struct, Enum
    {
        return EnumHelpers.GetValuesExceptDefault<TEnum>().GetEnumInValues(enumColumnName);
    }

    private static string GetBaseConstraints(string tableName, string columnName, string name)
    {
        return $"{Constants.ConstraintPrefix}_{tableName}_{columnName}_{name}";
    }

    private static string GetEnumInValues<TEnum>(this TEnum[] parameters, string enumName) where TEnum : struct, Enum
    {
        var values = string.Join(", ", parameters.Select(value => $"\'{value}\'"));

        return $"{enumName} IN ({values})";
    }
}
