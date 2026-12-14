namespace Motivation.HRWeb.Application.Services.MatrixIndicators;

/// <summary>
/// Единая политика оценки пороговых показателей матрицы.
/// </summary>
public interface IMatrixIndicatorPolicy
{
    /// <summary>
    /// Проверяет, выполнено ли пороговое условие отработанных часов (>= 75% от нормы).
    /// </summary>
    bool IsWorkedHoursNormMet(decimal? actualHours, decimal? standardHours);

    /// <summary>
    /// Возвращает визуальный статус для карточки «Отработано часов».
    /// </summary>
    MatrixIndicatorStatus EvaluateWorkedHours(decimal? actualHours, decimal? standardHours);

    /// <summary>
    /// Возвращает визуальный статус процента выполнения KPI.
    /// </summary>
    MatrixIndicatorStatus EvaluateAchievement(decimal achievement);
}
