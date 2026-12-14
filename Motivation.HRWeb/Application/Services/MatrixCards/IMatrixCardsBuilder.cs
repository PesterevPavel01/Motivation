using Motivation.Contracts.Dto;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixCards;

/// <summary>
/// Сервис расчёта метрик и сборки верхних KPI-карточек матрицы.
/// </summary>
public interface IMatrixCardsBuilder
{
    /// <summary>
    /// Формирует верхние карточки матрицы и возвращает вычисленные показатели за период.
    /// </summary>
    Task<MatrixCardsBuildResult> BuildAsync(
        EmployeePositionDto position,
        int month,
        int year,
        CancellationToken cancellationToken = default);
}
