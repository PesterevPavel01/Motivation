using System.Text.Json.Serialization;

namespace Motivation.Contracts.Dto.CalculateDto;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(PlannedKpiCalculationTaskResult), "planned")]
[JsonDerivedType(typeof(ProgressiveKpiCalculationTaskResult), "progressive")]
public abstract record KpiCalculationTaskResult
{
    public required Guid PositionKpiId { get; init; }
    public required Guid EmployeeId { get; init; }
    public DateTime PeriodFrom { get; init; }
    public DateTime PeriodTo { get; init; }
    public decimal Target { get; init; }
    public decimal Value { get; init; }
    public decimal BonusAmount { get; init; }
}

public sealed record PlannedKpiCalculationTaskResult : KpiCalculationTaskResult
{
    public decimal Achievement { get; init; }
    public decimal BonusPercent { get; init; }
}

public sealed record ProgressiveKpiCalculationTaskResult : KpiCalculationTaskResult
{
}
