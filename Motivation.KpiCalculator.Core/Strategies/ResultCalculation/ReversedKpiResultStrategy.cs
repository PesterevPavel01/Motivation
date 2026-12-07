using Calabonga.OperationResults;
using Motivation.Domain.Enum;

namespace Motivation.KpiCalculator.Core.Strategies.ResultCalculation;

/// <summary>
/// Стратегия расчёта планового обратного KPI.
/// </summary>
public sealed class ReversedKpiResultStrategy : PlannedKpiResultStrategy
{
    public override CalculationType CalculationType => CalculationType.Reversed;

    protected override Operation<decimal, string> CalculateAchievement(decimal actualValue, decimal target)
    {
        if (target == 0)
            return 0m;
        if (actualValue == 0)
            return Operation.Error("Actual value is 0 (division by zero)");

        return Math.Round((target / actualValue) * 100, 2);
    }
}
