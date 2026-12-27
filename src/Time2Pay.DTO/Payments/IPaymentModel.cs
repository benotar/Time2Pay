using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.Payments;

public interface IPaymentModel
{
    decimal Amount { get; }
    Currency Currency { get; }
    PaymentMethod PaymentMethod { get; }
    DateOnly PaidDate { get; }
    DateRange Period { get; }
    string? Comment { get; }
}
