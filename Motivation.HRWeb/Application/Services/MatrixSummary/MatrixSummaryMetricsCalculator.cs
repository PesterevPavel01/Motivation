using Motivation.HRWeb.Application.Services.MatrixIndicators;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Однопроходный калькулятор итоговых агрегатов матрицы.
/// </summary>
public sealed class MatrixSummaryMetricsCalculator(IMatrixIndicatorPolicy indicatorPolicy)
    : IMatrixSummaryMetricsCalculator
{
    public MatrixSummaryMetrics Calculate(MatrixSummaryContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var (nonPieceMotivation, nonPieceBonus, pieceBonus) = AggregateKpiSums(context.KpiRows);
        var workedHoursBonus = CalculateWorkedHoursBonus(context.StandardHours, context.ActualHours, nonPieceBonus);
        var deductionSum = AggregateDeductions(context);
        var extraPart = context.ExtraPart ?? 0m;
        var totalSalary = context.CalculatedSalary + extraPart + workedHoursBonus + pieceBonus - deductionSum;

        return new MatrixSummaryMetrics(
            NonPieceRateMotivationSum: nonPieceMotivation,
            NonPieceRateBonusSum: nonPieceBonus,
            PieceRateBonusSum: pieceBonus,
            WorkedHoursBonus: workedHoursBonus,
            DeductionSum: deductionSum,
            TotalSalary: totalSalary);
    }

    private static (decimal NonPieceMotivation, decimal NonPieceBonus, decimal PieceBonus) AggregateKpiSums(
        IReadOnlyList<KpiRowModel> kpiRows)
    {
        decimal nonPieceMotivation = 0m;
        decimal nonPieceBonus = 0m;
        decimal pieceBonus = 0m;

        foreach (var row in kpiRows)
        {
            if (row.IsPieceRate)
            {
                pieceBonus += row.Bonus;
                continue;
            }

            nonPieceBonus += row.Bonus;
            if (row is PlannedKpiRowModel planned)
                nonPieceMotivation += planned.MotivationPart;
        }

        return (nonPieceMotivation, nonPieceBonus, pieceBonus);
    }

    private decimal CalculateWorkedHoursBonus(
        decimal? standardHours,
        decimal? actualHours,
        decimal nonPieceBonus)
    {
        if (standardHours is not > 0m)
            return 0m;

        var factor = indicatorPolicy.IsWorkedHoursNormMet(actualHours, standardHours)
            ? 1m
            : (actualHours ?? 0m) / standardHours.Value;

        return nonPieceBonus * factor;
    }

    private static decimal AggregateDeductions(MatrixSummaryContext context)
    {
        var history = context.Position.DeductionHistory;
        if (history is null)
            return 0m;

        decimal sum = 0m;
        foreach (var item in history)
        {
            if (item is not null && item.Month == context.Month && item.Year == context.Year)
                sum += item.Value;
        }

        return sum;
    }
}
