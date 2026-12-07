using System.Text.Json.Serialization;

namespace Motivation.Contracts.Dto;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(PlannedKpiFactDto), "planned")]
[JsonDerivedType(typeof(ProgressiveKpiFactDto), "progressive")]
public abstract record KpiFactDto(decimal Value, decimal BonusAmount);

public sealed record PlannedKpiFactDto(
    decimal Value,
    decimal Achievement,
    decimal BonusPercent,
    decimal BonusAmount) : KpiFactDto(Value, BonusAmount);

public sealed record ProgressiveKpiFactDto(
    decimal Value,
    decimal BonusAmount) : KpiFactDto(Value, BonusAmount);
