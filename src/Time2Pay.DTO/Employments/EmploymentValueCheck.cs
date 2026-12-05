namespace Time2Pay.DTO.Employments;

public sealed record EmploymentValueCheck
{
    public required string EmployeeId { get; init; }
    public required bool Value { get; init; }
}
