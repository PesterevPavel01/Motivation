using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Сборщик упорядоченного списка итоговых строк таблицы матрицы.
/// </summary>
public interface IMatrixSummaryBuilder
{
    /// <summary>
    /// Формирует список итоговых строк из всех зарегистрированных провайдеров.
    /// </summary>
    IReadOnlyList<MatrixSummaryRowModel> Build(MatrixSummaryContext context);
}
