using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.Payments;

public sealed record UpdatePaymentModel : IPaymentModel
{
    public required decimal Amount { get; init; }
    public required Currency Currency { get; init; }
    public required PaymentMethod PaymentMethod { get; init; }
    public required DateOnly PaidDate { get; init; }
    public required DateRange Period { get; init; }
    public string? Comment { get; init; }
}
