using Time2Pay.Shared.ValueObjects;

namespace Time2Pay.DTO.Employments;

public sealed record EmploymentModel : IEmploymentModel
{
    public required string Id { get; init; }
    public required string UserId { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset? LastModifiedAtUtc { get; init; }
    public required OpenDateRange Period { get; init; }
    public required string Name { get; init; }
    public required string? Description { get; init; }
}
