using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.Employments;

public sealed record UpdateEmploymentModel : IEmploymentModel
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public DateRange Period { get; init; }
}
