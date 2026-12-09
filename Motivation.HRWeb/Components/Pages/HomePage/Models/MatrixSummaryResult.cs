namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

/// <summary>
/// Результат построения итоговых строк матрицы, сгруппированный по секциям таблицы.
/// </summary>
public sealed record MatrixSummaryResult(
    IReadOnlyList<MatrixSummaryRowModel> BeforePieceRateRows,
    IReadOnlyList<MatrixSummaryRowModel> BottomRows)
{
    public static MatrixSummaryResult Empty { get; } = new([], []);
}
