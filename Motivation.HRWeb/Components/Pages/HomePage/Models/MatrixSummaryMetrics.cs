namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

/// <summary>
/// Согласованный снимок агрегированных показателей матрицы за выбранный период.
/// </summary>
public readonly record struct MatrixSummaryMetrics(
    decimal NonPieceRateMotivationSum,
    decimal NonPieceRateBonusSum,
    decimal PieceRateBonusSum,
    decimal WorkedHoursBonus,
    decimal DeductionSum,
    decimal TotalSalary);
