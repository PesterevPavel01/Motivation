namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

/// <summary>
/// Модель итоговой строки в таблице показателей матрицы.
/// </summary>
public sealed record MatrixSummaryRowModel(
    string Title,
    decimal BonusValue,
    decimal? MotivationPartValue = null,
    MatrixSummaryRowPlacement Placement = MatrixSummaryRowPlacement.Bottom,
    MatrixSummaryRowStyle Style = MatrixSummaryRowStyle.Default);
