using Motivation.Contracts.Dto;

namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

/// <summary>
/// Контекст входных данных матрицы за выбранный период для расчёта итоговых строк.
/// </summary>
public sealed record MatrixSummaryContext(
    EmployeeDto Employee,
    EmployeePositionDto Position,
    int Month,
    int Year,
    IReadOnlyList<KpiRowModel> KpiRows,
    decimal? StandardHours,
    decimal? ActualHours,
    decimal? ExtraPart,
    decimal CalculatedSalary);
