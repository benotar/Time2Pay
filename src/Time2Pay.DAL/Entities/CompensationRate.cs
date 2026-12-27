using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DAL.Entities;

public sealed class CompensationRate : AuditEntity, IEmploymentScoped, IPrefix
{
    public string EmploymentId { get; set; }
    public RateType RateType { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public OpenDateRange Period { get; set; }

    // Nav props
    public Employment Employment { get; set; }

    // Other
    public static string Prefix => "rate_";
}
