using Motivation.Contracts.Dto;
using Motivation.Domain.Entities.Kpis;

namespace Motivation.Application.Mappings;

public static class KpiFactMapper
{
    public static KpiFactDto? MapToDto(this KpiFact? source) => source switch
    {
        null => null,
        PlannedKpiFact planned => new PlannedKpiFactDto(
            Value: planned.Fact.Value,
            Achievement: planned.Achievement.Value,
            BonusPercent: planned.BonusPercent.Value,
            BonusAmount: planned.BonusAmount.Value),
        ProgressiveKpiFact progressive => new ProgressiveKpiFactDto(
            Value: progressive.Fact.Value,
            BonusAmount: progressive.BonusAmount.Value),
        _ => throw new ArgumentOutOfRangeException(nameof(source))
    };
}
