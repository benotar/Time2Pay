using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DAL.Entities;

public sealed class Payment : AuditEntity, IEmploymentScoped, IPrefix
{
    public string EmploymentId { get; set; }
    
    public decimal Amount { get; set; }
    
    public Currency Currency { get; set; }
    
    public PaymentMethod PaymentMethod { get; set; }
    
    public DateOnly PaidDate { get; set; }
    
    public DateRange Period { get; set; }
    
    public string? Comment { get; set; }

    // Nav props
    public Employment Employment { get; set; }

    // Other
    public static string Prefix => "payment_";
}
