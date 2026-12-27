using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.Employments;

public sealed record UpdateEmploymentModel : IEmploymentModel
{
    public required OpenDateRange Period { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
}
