using Motivation.Application.Mappings;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Mappings;

public static class KpiRowModelMapper
{
    public static KpiRowModel ToKpiRowModel(
        this PositionKpiDto kpi,
        KpiTargetDto? target,
        decimal motivationPart)
    {
        var fact = target?.Fact;
        var isProgressive = kpi.Kpi?.CalculationType == CalculationType.Progressive.ToRussianString()
            || kpi.Kpi?.CalculationType == CalculationType.FixedRatePerUnit.ToRussianString();

        if (isProgressive)
        {
            return new ProgressiveKpiRowModel
            {
                Type = kpi.Kpi?.KpiType ?? string.Empty,
                OrderNumber = kpi.OrderNumber,
                KpiTitle = kpi.KpiTitle ?? string.Empty,
                MeasurementUnit = kpi.Kpi?.MeasurementUnit?.Title ?? string.Empty,
                TargetId = target?.Id,
                Target = target?.Target ?? 0,
                WeightPercent = kpi.Weight * 100m,
                Fact = fact?.Value ?? 0,
                Bonus = fact?.BonusAmount ?? 0
            };
        }

        var plannedFact = fact as PlannedKpiFactDto;

        return new PlannedKpiRowModel
        {
            Type = kpi.Kpi?.KpiType ?? string.Empty,
            OrderNumber = kpi.OrderNumber,
            KpiTitle = kpi.KpiTitle ?? string.Empty,
            MeasurementUnit = kpi.Kpi?.MeasurementUnit?.Title ?? string.Empty,
            TargetId = target?.Id,
            Target = target?.Target ?? 0,
            WeightPercent = kpi.Weight * 100m,
            MotivationPart = motivationPart * kpi.Weight,
            Fact = fact?.Value ?? 0,
            Achievement = plannedFact?.Achievement ?? 0,
            BonusPercent = plannedFact?.BonusPercent ?? 0,
            Bonus = fact?.BonusAmount ?? 0
        };
    }

    public static IEnumerable<KpiRowModel> ToKpiRowModels(
        this IEnumerable<PositionKpiDto> kpis,
        EmployeePositionDto position,
        int month,
        int year,
        decimal motivationPart)
    {
        var periodStart = new DateTime(year, month, 1, 0, 0, 0);
        var periodEnd = new DateTime(year, month, DateTime.DaysInMonth(year, month), 0, 0, 0);

        return kpis
            .Where(kpi => kpi.ValidFrom <= periodEnd && kpi.ValidTo >= periodStart)
            .Select(kpi =>
            {
                var target = kpi.Targets?
                    .FirstOrDefault(t => t.ValidFrom <= periodEnd && t.ValidTo >= periodStart);

                return kpi.ToKpiRowModel(target, motivationPart);
            })
            .OrderBy(row => row.IsPieceRate)
            .ThenBy(row => row.OrderNumber)
            .ToList();
    }
}
