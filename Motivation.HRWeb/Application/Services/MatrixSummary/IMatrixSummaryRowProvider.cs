using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Провайдер расчёта одной итоговой строки таблицы матрицы.
/// </summary>
public interface IMatrixSummaryRowProvider
{
    /// <summary>
    /// Порядок отображения строки в таблице (меньше — выше).
    /// </summary>
    int Order { get; }

    /// <summary>
    /// Рассчитывает итоговую строку на основе контекста матрицы и предрассчитанных агрегатов.
    /// </summary>
    MatrixSummaryRowModel? Calculate(MatrixSummaryContext context, MatrixSummaryMetrics metrics);
}
