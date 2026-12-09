using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Калькулятор единого снимка агрегированных показателей матрицы.
/// </summary>
public interface IMatrixSummaryMetricsCalculator
{
    /// <summary>
    /// Рассчитывает все агрегаты матрицы за один проход по входным данным.
    /// </summary>
    MatrixSummaryMetrics Calculate(MatrixSummaryContext context);
}
