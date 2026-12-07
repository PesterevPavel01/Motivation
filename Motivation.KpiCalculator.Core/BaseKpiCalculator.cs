using Calabonga.OperationResults;
using Microsoft.Extensions.Logging;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Contracts.Interfaces;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCalculator.Core;

public abstract class BaseKpiCalculator<TDto> : ICalculator
    where TDto : class
{
    protected readonly IKpiQueryBuilder<TDto> _queryBuilder;
    protected readonly ILogger<BaseKpiCalculator<TDto>> _logger;
    private readonly IEnumerable<IKpiResultCalculationStrategy> _resultStrategies;

    protected BaseKpiCalculator(
        IKpiQueryBuilder<TDto> queryBuilder,
        ILogger<BaseKpiCalculator<TDto>> logger,
        IEnumerable<IKpiResultCalculationStrategy> resultStrategies)
    {
        _queryBuilder = queryBuilder;
        _logger = logger;
        _resultStrategies = resultStrategies;
    }

    public abstract KpiType KpiType { get; }
    public abstract ICalculationStrategy<TDto>? GetStrategy(KpiCalculationTask task);

    public async Task<Operation<KpiCalculationTaskResult, string>> CalculateKpiAsync(
        KpiCalculationTask task,
        CancellationToken cancellationToken = default)
    {
        if (task is null)
            return Operation.Error("KpiCalculationTask not found!");

        try
        {
            var queryResult = await BuildQueryAsync(task, cancellationToken);
            if (queryResult is null)
                return Operation.Error("Query result is null");

            var strategy = GetStrategy(task);
            if (strategy is null)
                return Operation.Error("Strategy not found!");

            var actualValue = strategy.Calculate(queryResult.Transactions, task.MeasurementUnit);
            if (!actualValue.Ok)
                return Operation.Error(actualValue.Error);

            if (!Enum.TryParse<CalculationType>(task.CalculationType, ignoreCase: true, out var calculationType))
                return Operation.Error($"Unknown calculation type: {task.CalculationType}");

            var resultStrategy = _resultStrategies.FirstOrDefault(x => x.CalculationType == calculationType);
            if (resultStrategy is null)
                return Operation.Error($"Result calculation strategy for {calculationType} not found!");

            return resultStrategy.Calculate(task, actualValue.Result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error calculating {KpiType} KPI for Employee {EmployeeId}", KpiType, task.EmployeeId);
            return Operation.Error($"Error calculating {KpiType} KPI for Employee {task.EmployeeId}. Exception: {exception.Message}");
        }
    }

    protected virtual async Task<KpiQueryResult<TDto>?> BuildQueryAsync(
        KpiCalculationTask task,
        CancellationToken cancellationToken)
    {
        return await _queryBuilder
            .SetPeriod(task.PeriodFrom, task.PeriodTo)
            .InitializeFilters(task.KpiFilters)
            .BuildAsync(cancellationToken);
    }
}
