namespace Time2Pay.Shared;

public static class Constants
{
    // Routes
    public const string RouteEmployments = "employments";
    public const string RouteWorkDays = "employments/{employmentId}/workdays";
    public const string RouteCompensationRates = "employments/{employmentId}/rates";

    // Messages
    public const string RequiredMessage = "The value is required";
    public const string IdPrefixMessage = "The Id must start with respective prefix";
    public const string NotNullMessage = "The value must not be null";
    public const string NotContainsSecondsMessage = "The value must not contain seconds";

    // Validation
    public const int IdMaxLength = 500;
    public const int NameMaxLength = 100;
    public const int NameMinLength = 3;
    public const int EmailMaxLength = 300;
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
