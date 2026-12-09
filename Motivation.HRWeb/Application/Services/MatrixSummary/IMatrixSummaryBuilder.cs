using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Сборщик упорядоченного списка итоговых строк таблицы матрицы.
/// </summary>
public interface IMatrixSummaryBuilder
{
    /// <summary>
    /// Формирует сгруппированные по секциям итоговые строки из всех зарегистрированных провайдеров.
    /// </summary>
    MatrixSummaryResult Build(MatrixSummaryContext context);
}
