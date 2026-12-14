using Motivation.Contracts.Dto;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixKpiRows;

/// <summary>
/// Сервис формирования строк KPI таблицы матрицы за выбранный период.
/// </summary>
public interface IMatrixKpiRowsBuilder
{
    /// <summary>
    /// Строит полный, несдельный и сдельный списки строк KPI для должности и периода.
    /// </summary>
    MatrixKpiRowsResult Build(EmployeePositionDto position, int month, int year);
}
