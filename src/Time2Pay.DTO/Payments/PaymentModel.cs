using Time2Pay.Shared.Enums;
using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.Payments;

public sealed record PaymentModel
{
    public required string Id { get; init; }
    public required string EmploymentId { get; init; }
    public required decimal Amount { get; init; }
    public required Currency Currency { get; init; }
    public required PaymentMethod PaymentMethod { get; init; }
    public required DateOnly PaidDate { get; init; }
    public required DateRange Period { get; init; }
    public required string? Comment { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public required DateTimeOffset? LastModifiedAtUtc { get; init; }
}
