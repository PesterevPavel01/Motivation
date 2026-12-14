using Motivation.Application.Mappings;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.HRWeb.Application.Services.MatrixIndicators;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Mappings;

public static class KpiRowModelMapper
{
    public static KpiRowModel ToKpiRowModel(
        this PositionKpiDto kpi,
        KpiTargetDto? target,
        decimal motivationPart,
        Func<decimal, MatrixIndicatorStatus> evaluateAchievement)
    {
        ArgumentNullException.ThrowIfNull(kpi);
        ArgumentNullException.ThrowIfNull(evaluateAchievement);

        return IsProgressiveCalculation(kpi)
            ? CreateProgressiveRow(kpi, target)
            : CreatePlannedRow(kpi, target, motivationPart, evaluateAchievement);
    }

    public static IEnumerable<KpiRowModel> ToKpiRowModels(
        this IEnumerable<PositionKpiDto> kpis,
        int month,
        int year,
        decimal motivationPart,
        Func<decimal, MatrixIndicatorStatus> evaluateAchievement)
    {
        ArgumentNullException.ThrowIfNull(kpis);
        ArgumentNullException.ThrowIfNull(evaluateAchievement);

        var periodStart = new DateTime(year, month, 1, 0, 0, 0);
        var periodEnd = new DateTime(year, month, DateTime.DaysInMonth(year, month), 0, 0, 0);

        return kpis
            .Where(kpi => kpi.ValidFrom <= periodEnd && kpi.ValidTo >= periodStart)
            .Select(kpi =>
            {
                var target = kpi.Targets?
                    .FirstOrDefault(t => t.ValidFrom <= periodEnd && t.ValidTo >= periodStart);

                return kpi.ToKpiRowModel(target, motivationPart, evaluateAchievement);
            })
            .OrderBy(row => row.IsPieceRate)
            .ThenBy(row => row.OrderNumber)
            .ToList();
    }

    private static bool IsProgressiveCalculation(PositionKpiDto kpi)
        => kpi.Kpi?.CalculationType == CalculationType.Progressive.ToRussianString()
            || kpi.Kpi?.CalculationType == CalculationType.FixedRatePerUnit.ToRussianString();

    private static ProgressiveKpiRowModel CreateProgressiveRow(PositionKpiDto kpi, KpiTargetDto? target)
    {
        var fact = target?.Fact;
        return new ProgressiveKpiRowModel
        {
            Type = kpi.Kpi?.KpiType ?? string.Empty,
            OrderNumber = kpi.OrderNumber,
            KpiTitle = kpi.KpiTitle ?? string.Empty,
            MeasurementUnit = kpi.Kpi?.MeasurementUnit?.Title ?? string.Empty,
            TargetId = target?.Id,
            Target = target?.Target ?? 0m,
            WeightPercent = kpi.Weight * 100m,
            Fact = fact?.Value ?? 0m,
            Bonus = fact?.BonusAmount ?? 0m
        };
    }

    private static PlannedKpiRowModel CreatePlannedRow(
        PositionKpiDto kpi,
        KpiTargetDto? target,
        decimal motivationPart,
        Func<decimal, MatrixIndicatorStatus> evaluateAchievement)
    {
        var plannedFact = target?.Fact as PlannedKpiFactDto;
        var achievement = plannedFact?.Achievement ?? 0m;

        return new PlannedKpiRowModel
        {
            Type = kpi.Kpi?.KpiType ?? string.Empty,
            OrderNumber = kpi.OrderNumber,
            KpiTitle = kpi.KpiTitle ?? string.Empty,
            MeasurementUnit = kpi.Kpi?.MeasurementUnit?.Title ?? string.Empty,
            TargetId = target?.Id,
            Target = target?.Target ?? 0m,
            WeightPercent = kpi.Weight * 100m,
            MotivationPart = motivationPart * kpi.Weight,
            Fact = target?.Fact?.Value ?? 0m,
            Achievement = achievement,
            BonusPercent = plannedFact?.BonusPercent ?? 0m,
            Bonus = target?.Fact?.BonusAmount ?? 0m,
            AchievementStatus = evaluateAchievement(achievement)
        };
    }
}
