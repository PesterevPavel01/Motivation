using Calabonga.OperationResults;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Enum;

namespace Motivation.KpiCalculator.Core.Interfaces;

/// <summary>
/// Стратегия расчёта итогового результата KPI по порядку расчёта.
/// </summary>
public interface IKpiResultCalculationStrategy
{
    CalculationType CalculationType { get; }

    Operation<KpiCalculationTaskResult, string> Calculate(KpiCalculationTask task, decimal actualValue);
}
