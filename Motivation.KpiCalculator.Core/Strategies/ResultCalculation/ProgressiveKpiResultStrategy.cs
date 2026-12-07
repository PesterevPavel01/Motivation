using Calabonga.OperationResults;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCalculator.Core.Strategies.ResultCalculation;

/// <summary>
/// Стратегия расчёта сдельного KPI (без Achievement, BonusPercent, Weight и MotivationPart).
/// </summary>
public sealed class ProgressiveKpiResultStrategy : IKpiResultCalculationStrategy
{
    public CalculationType CalculationType => CalculationType.Progressive;

    public Operation<KpiCalculationTaskResult, string> Calculate(KpiCalculationTask task, decimal actualValue)
    {
        if (task.Target == 0)
            return Operation.Error("Target is 0");

        var bonusAmount = Math.Round(task.Target / 100 * actualValue, 2);

        return new ProgressiveKpiCalculationTaskResult
        {
            PeriodFrom = task.PeriodFrom,
            PeriodTo = task.PeriodTo,
            PositionKpiId = task.PositionKpiId,
            EmployeeId = task.EmployeeId,
            Target = task.Target,
            Value = Math.Round(actualValue, 2),
            BonusAmount = bonusAmount
        };
    }
}
