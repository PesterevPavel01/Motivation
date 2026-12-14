namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

/// <summary>
/// Результат расчёта и сборки верхних KPI-карточек матрицы.
/// </summary>
public sealed record MatrixCardsBuildResult(
    IReadOnlyList<HomeModel> Cards,
    decimal? StandardHours,
    decimal? ActualHours,
    decimal? ExtraPart,
    decimal Salary);
