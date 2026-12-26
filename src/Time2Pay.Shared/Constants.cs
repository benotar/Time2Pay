namespace Time2Pay.Shared;

public static class Constants
{
    // Routes
    public const string RouteEmployments = "employments";
    public const string RouteWorkDays = "employments/{employmentId}/workdays";
    public const string RouteCompensationRates = "employments/{employmentId}/rates";
    public const string RoutePayments = "employments/{employmentId}/payments";

    // Messages
    public const string RequiredMessage = "The value is required";
    public const string NotContainsSecondsMessage = "The value must not contain seconds";

    // {Placeholders} are filled in by FluentValidation
    public const string NameRequiredMessage = "Name is required";
    public const string NameLengthMessage = "Name must be between {MinLength} and {MaxLength} characters";
    public const string DescriptionMaxLengthMessage = "Description must not exceed {MaxLength} characters";
    public const string CommentMaxLengthMessage = "Comment must not exceed {MaxLength} characters";

    public const string PeriodRequiredMessage = "Period is required";
    public const string StartDateMinMessage = "Start date must be {ComparisonValue:yyyy-MM-dd} or later";
    public const string EndDateAfterStartDateMessage = "End date must be after start date";
    public const string EndDateMaxMessage = "End date must be within 2 years from today";

    public const string AmountPositiveMessage = "Amount must be greater than 0";
    public const string AmountMaxMessage = "Amount must not exceed {ComparisonValue:N0}";
    public const string AmountScaleMessage = "Amount must have at most {ExpectedScale} decimal places";
    public const string RateTypeUnknownMessage = "Unknown rate type";
    public const string RateTypeRequiredMessage = "Rate type is required";
    public const string PaymentMethodUnknownMessage = "Unknown payment method";
    public const string PaymentMethodRequiredMessage = "Payment method is required";
    public const string CurrencyUnknownMessage = "Unknown currency";
    public const string CurrencyRequiredMessage = "Currency is required";

    public const string DayTypeUnknownMessage = "Unknown day type";
    public const string DayTypeRequiredMessage = "Day type is required";
    public const string StartTimeRequiredMessage = "Start time is required";
    public const string StartTimeNotAllowedMessage = "Start time is only allowed for work days";
    public const string EndTimeRequiredMessage = "End time is required";
    public const string EndTimeNotAllowedMessage = "End time is only allowed for work days";
    public const string EndTimeAfterStartTimeMessage = "End time must be after start time";
    public const string BreakNotNegativeMessage = "Break must not be negative";
    public const string BreakWithinShiftMessage = "Break cannot be longer than the tracked period";
    public const string BreakNotAllowedMessage = "Break cannot be specified when dayType is not 'Work'";

    // Validation
    public const int IdMaxLength = 500;
    public const int NameMaxLength = 100;
    public const int NameMinLength = 3;
    public const int DescriptionMaxLength = 500;
    public const int CommentMaxLength = 500;
    public const int MinPageSize = 1;
    public const int MaxPageSize = 100;

    // Properties
    public const string PropertyPeriodDate = "period_date";
    public const string PropertyPeriodTime = "period_time";
    public const string PropertyStartDate = "start_date";
    public const string PropertyEndDate = "end_date";
    public const string PropertyStartedAt = "started_at";
    public const string PropertyEndedAt = "ended_at";
    public const string PropertyCurrency = "currency";
    public const string PropertyDayType = "day_type";
    public const string PropertyPaymentMethod = "payment_method";
    public const string PropertyRateType = "rate_type";
    public const string PropertySalaryType = "salary_type";
    public const string PropertyBreakMinutes = "break_minutes";
    public const string PropertyIsDeleted = "is_deleted";

    // Names
    public const string ApplicationSchema = "time_2_pay";
    public const string DatabaseSection = "Database";

    public const string TableEmployments = "employments";
    public const string TableCompensationRates = "compensation_rates";
    public const string TableWorkDays = "work_days";
    public const string TablePayments = "payments";

    public const string ConstraintPrefix = "ck";
    public const string IsValidSnakeCase = "is_valid";
}
