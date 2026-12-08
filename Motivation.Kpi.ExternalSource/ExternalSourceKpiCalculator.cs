using Calabonga.OperationResults;
using Microsoft.Extensions.Logging;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Contracts.Interfaces;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.KpiExternalSourceCalculator.Interfaces;

namespace Motivation.KpiExternalSourceCalculator;

public sealed class ExternalSourceKpiCalculator : ICalculator
{
    private readonly IEnumerable<IExternalKpiDataProvider> _providers;
    private readonly IEnumerable<IKpiResultCalculationStrategy> _resultStrategies;
    private readonly ILogger<ExternalSourceKpiCalculator> _logger;

    public ExternalSourceKpiCalculator(
        IEnumerable<IExternalKpiDataProvider> providers,
        IEnumerable<IKpiResultCalculationStrategy> resultStrategies,
        ILogger<ExternalSourceKpiCalculator> logger)
    {
        _providers = providers;
        _resultStrategies = resultStrategies;
        _logger = logger;
    }

    public KpiType KpiType => KpiType.ExternalSource;

    public async Task<Operation<KpiCalculationTaskResult, string>> CalculateKpiAsync(
        KpiCalculationTask task,
        CancellationToken cancellationToken = default)
    {
        if (task is null)
            return Operation.Error("KpiCalculationTask not found!");

        if (string.IsNullOrWhiteSpace(task.ExternalSourceKey))
            return Operation.Error("ExternalSourceKey is not specified in KpiCalculationTask!");

        try
        {
            var provider = _providers.FirstOrDefault(x =>
                string.Equals(x.SourceKey, task.ExternalSourceKey, StringComparison.OrdinalIgnoreCase));

            if (provider is null)
                return Operation.Error($"External KPI data provider for '{task.ExternalSourceKey}' not found!");

            var factResult = await provider.GetValueAsync(task, cancellationToken);
            if (!factResult.Ok)
                return Operation.Error(factResult.Error);

            if (!Enum.TryParse<CalculationType>(task.CalculationType, ignoreCase: true, out var calculationType))
                return Operation.Error($"Unknown calculation type: {task.CalculationType}");

            var resultStrategy = _resultStrategies.FirstOrDefault(x => x.CalculationType == calculationType);
            if (resultStrategy is null)
                return Operation.Error($"Result calculation strategy for {calculationType} not found!");

            return resultStrategy.Calculate(task, factResult.Result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error calculating {KpiType} KPI for Employee {EmployeeId}", KpiType, task.EmployeeId);
            return Operation.Error($"Error calculating {KpiType} KPI for Employee {task.EmployeeId}. Exception: {exception.Message}");
        }
    }
}
