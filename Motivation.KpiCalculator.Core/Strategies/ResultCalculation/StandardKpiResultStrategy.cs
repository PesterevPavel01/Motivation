using Calabonga.OperationResults;
using Motivation.Domain.Enum;

namespace Motivation.KpiCalculator.Core.Strategies.ResultCalculation;

/// <summary>
/// Стратегия расчёта планового стандартного KPI.
/// </summary>
public sealed class StandardKpiResultStrategy : PlannedKpiResultStrategy
{
    public override CalculationType CalculationType => CalculationType.Standard;

    protected override Operation<decimal, string> CalculateAchievement(decimal actualValue, decimal target)
    {
        if (target == 0)
            return Operation.Error("Target is 0");

        return Math.Round((actualValue / target) * 100, 2);
    }
}
