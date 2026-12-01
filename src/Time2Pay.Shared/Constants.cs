using Time2Pay.Shared.Enums;

namespace Time2Pay.Shared;

public static class Constants
{
    #region API

    public const string EmploymentsRoute = "employments";
    public const string WorkDaysRoute = "employments/{employmentId}/workdays";
    public const string CompensationRatesRoute = "employments/{employmentId}/rates";

    #endregion

    #region BLL

    public const int MinPageSize = 1;
    public const int MaxPageSize = 100;

    public const string RequiredMessage = "The value is required";
    public const string IdPrefixMessage = "The Id must start with respective prefix";
    public const string NotNullMessage = "The value must not be null";
    public const string NotContainsSecondsMessage = "The value must not contain seconds";

    #endregion

    #region DAL

    // Id
    public const int IdMaxLength = 500;

    // Name
    public const int NameMaxLength = 100;
    public const int NameMinLength = 3;

    // Email
    public const int EmailMaxLength = 300;

    // Description
    public const int DescriptionMaxLength = 500;

    // Comment
    public const int CommentMaxLength = 500;

    public const string ApplicationSchema = "time_2_pay";

    public const string DatabaseSection = "Database";

    public const string WorkDayShiftTime = "(EXTRACT(EPOCH FROM (ended_at - started_at)) / 60)";
    public const string DurationMinutesComputedColumnSql = $"{WorkDayShiftTime}::int - break_minutes";

    // Properties
    public const string PropertyStart = "start_date";
    public const string PropertyEnd = "end_date";

    // Common

    // SQL CHECK allows true and NULL, but doesn't false.
    // If end_date is null the expression end_date >= start_date returns NULL, not false, and it will be passed to the table.
    // Explicit rule helps those who are unaware of such behavior.
    public const string EndDateAfterStartDateConstraint = "end_date IS NULL OR end_date >= start_date";

    // Employments
    public const string EmploymentsEndDateAfterStartDateConstraintName = "ck_employments_end_date_after_start_date";

    // WorkDays
    public const string WorkDaysDayTypeIsValidConstraintName = "ck_work_days_day_type_is_valid";

    public const string WorkDaysDayTypeIsValidConstraint =
        $"day_type IN ('{nameof(DayType.Work)}', '{nameof(DayType.Vacation)}', '{nameof(DayType.SickLeave)}', '{nameof(DayType.DayOff)}')";

    public const string WorkDaysBreakMinutesConstraintName = "ck_work_days_break_minutes_non_negative";
    public const string WorkDaysBreakMinutesConstraint = "break_minutes >= 0";

    public const string WorkDaysTimesMatchDayTypeConstraintName = "ck_work_days_times_match_day_type";

    public const string WorkDaysTimesMatchDayTypeConstraint = $"""
                                                               (day_type = '{nameof(DayType.Work)}' AND started_at IS NOT NULL AND ended_at IS NOT NULL) 
                                                               OR (day_type <> '{nameof(DayType.Work)}' AND started_at IS NULL AND ended_at IS NULL)
                                                               """;

    public const string WorkDaysEndedAfterStartedConstraintName = "ck_work_days_ended_after_started";
    public const string WorkDaysEndedAfterStartedConstraint = "ended_at > started_at";

    public const string WorkDaysBreakWithinShiftConstraintName = "ck_work_days_break_within_shift";
    public const string WorkDaysBreakWithinShiftConstraint = $"break_minutes <= {WorkDayShiftTime}";

    public const string BtreeGist = "btree_gist";

    // CompensationRates
    public const string CompensationRatesRateTypeIsValidConstraintName = "ck_compensation_rates_rate_type_is_valid";

    public const string CompensationRatesRateTypeIsValidConstraint =
        $"rate_type IN ('{nameof(RateType.Hourly)}', '{nameof(RateType.Monthly)}')";

    public const string CompensationRatesCurrencyIsValidConstraintName = "ck_compensation_rates_currency_is_valid";

    public const string CompensationRatesCurrencyIsValidConstraint =
        $"currency IN ('{nameof(Currency.Uah)}', '{nameof(Currency.Usd)}', '{nameof(Currency.Eur)}')";

    public const string CompensationRatesEndDateAfterStartDateConstraintName = "ck_compensation_rates_end_date_after_start_date";

    #endregion
}
