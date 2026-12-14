namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

/// <summary>
/// Сгруппированный результат построения строк KPI таблицы матрицы.
/// </summary>
public sealed record MatrixKpiRowsResult(
    IReadOnlyList<KpiRowModel> AllRows,
    IReadOnlyList<KpiRowModel> NonPieceRateRows,
    IReadOnlyList<KpiRowModel> PieceRateRows);
