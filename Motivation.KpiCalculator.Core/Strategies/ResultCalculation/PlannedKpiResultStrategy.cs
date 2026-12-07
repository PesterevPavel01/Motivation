using Calabonga.OperationResults;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCalculator.Core.Strategies.ResultCalculation;

/// <summary>
/// Базовая стратегия расчёта планового KPI по общей шкале премирования.
/// </summary>
public abstract class PlannedKpiResultStrategy : IKpiResultCalculationStrategy
{
    public abstract CalculationType CalculationType { get; }

    public Operation<KpiCalculationTaskResult, string> Calculate(KpiCalculationTask task, decimal actualValue)
    {
        if (task.Weight == 0)
            return Operation.Error("Weight is 0");
        if (task.MotivationPart == 0)
            return Operation.Error("MotivationPart is 0");

        var achievementResult = CalculateAchievement(actualValue, task.Target);
        if (!achievementResult.Ok)
            return Operation.Error(achievementResult.Error);

        var achievement = achievementResult.Result;
        var bonusPercent = CalculateBonusPercent(achievement);
        var bonusAmount = Math.Round(bonusPercent / 100 * task.Weight * task.MotivationPart, 2);

        return new PlannedKpiCalculationTaskResult
        {
            PeriodFrom = task.PeriodFrom,
            PeriodTo = task.PeriodTo,
            PositionKpiId = task.PositionKpiId,
            EmployeeId = task.EmployeeId,
            Target = task.Target,
            Value = Math.Round(actualValue, 2),
            Achievement = Math.Round(achievement, 2),
            BonusPercent = Math.Round(bonusPercent, 2),
            BonusAmount = bonusAmount
        };
    }

    protected abstract Operation<decimal, string> CalculateAchievement(decimal actualValue, decimal target);

    private static decimal CalculateBonusPercent(decimal achievement)
    {
        if (achievement < 90) return 0;
        if (achievement >= 100) return 100;
        return Math.Round(50 + 5 * (achievement - 90), 2);
    }
}
