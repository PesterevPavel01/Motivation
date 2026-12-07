using Calabonga.OperationResults;
using Microsoft.Extensions.Logging;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Contracts.Interfaces;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCompanyShareCalculator;

public sealed class CompanyShareKpiCalculator : ICalculator
{
    private readonly CompanyShareKpiQueryBuilder _queryBuilder;
    private readonly ISalesCalculationStrategyResolver _strategyResolver;
    private readonly IEnumerable<IKpiResultCalculationStrategy> _resultStrategies;
    private readonly ILogger<CompanyShareKpiCalculator> _logger;

    public CompanyShareKpiCalculator(
        CompanyShareKpiQueryBuilder queryBuilder,
        ISalesCalculationStrategyResolver strategyResolver,
        IEnumerable<IKpiResultCalculationStrategy> resultStrategies,
        ILogger<CompanyShareKpiCalculator> logger)
    {
        _queryBuilder = queryBuilder;
        _strategyResolver = strategyResolver;
        _resultStrategies = resultStrategies;
        _logger = logger;
    }

    public KpiType KpiType => KpiType.CompanyShareInTotalSales;

    public async Task<Operation<KpiCalculationTaskResult, string>> CalculateKpiAsync(
        KpiCalculationTask task,
        CancellationToken cancellationToken = default)
    {
        if (task is null)
            return Operation.Error("KpiCalculationTask not found!");

        try
        {
            var queryResult = await _queryBuilder
                .SetPeriod(task.PeriodFrom, task.PeriodTo)
                .InitializeFilters(task.KpiFilters)
                .BuildAsync(cancellationToken);

            var denominatorTransactions = queryResult.Transactions.ToList();
            var numeratorTransactions = ApplyTargetCompanyFilter(denominatorTransactions, task.KpiFilters);

            var shareResult = CalculateSharePercentage(numeratorTransactions, denominatorTransactions, task.MeasurementUnit);
            if (!shareResult.Ok)
                return Operation.Error(shareResult.Error);

            if (!Enum.TryParse<CalculationType>(task.CalculationType, ignoreCase: true, out var calculationType))
                return Operation.Error($"Unknown calculation type: {task.CalculationType}");

            var resultStrategy = _resultStrategies.FirstOrDefault(x => x.CalculationType == calculationType);
            if (resultStrategy is null)
                return Operation.Error($"Result calculation strategy for {calculationType} not found!");

            return resultStrategy.Calculate(task, shareResult.Result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error calculating {KpiType} KPI for Employee {EmployeeId}", KpiType, task.EmployeeId);
            return Operation.Error($"Error calculating {KpiType} KPI for Employee {task.EmployeeId}. Exception: {exception.Message}");
        }
    }

    private static IReadOnlyCollection<CustomerTransactionDto> ApplyTargetCompanyFilter(
        IReadOnlyCollection<CustomerTransactionDto> denominatorTransactions,
        IEnumerable<KpiFilterDto> kpiFilters)
    {
        var targetFilters = (kpiFilters ?? [])
            .Where(x => x.Type == KpiFilterType.TargetCompany && !string.IsNullOrWhiteSpace(x.Title))
            .ToList();

        if (targetFilters.Count == 0)
            return [];

        var includeCodes = targetFilters
            .Where(x => x.Include)
            .Select(x => x.Title)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var excludeCodes = targetFilters
            .Where(x => !x.Include)
            .Select(x => x.Title)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return denominatorTransactions
            .Where(t => t.Company is not null
                && (!includeCodes.Any() || includeCodes.Contains(t.Company.Code))
                && (!excludeCodes.Any() || !excludeCodes.Contains(t.Company.Code)))
            .ToList();
    }

    private Operation<decimal, string> CalculateSharePercentage(
        IReadOnlyCollection<CustomerTransactionDto> numeratorTransactions,
        IReadOnlyCollection<CustomerTransactionDto> denominatorTransactions,
        MeasurementUnitDto measurementUnit)
    {
        var strategy = _strategyResolver.Resolve(measurementUnit);
        if (strategy is null)
            return Operation.Error("Sales calculation strategy not found!");

        var denominatorResult = strategy.Calculate(denominatorTransactions, measurementUnit);
        if (!denominatorResult.Ok)
            return Operation.Error(denominatorResult.Error);

        if (denominatorResult.Result == 0m)
            return 0m;

        var numeratorResult = strategy.Calculate(numeratorTransactions, measurementUnit);
        if (!numeratorResult.Ok)
            return Operation.Error(numeratorResult.Error);

        return Math.Round((numeratorResult.Result / denominatorResult.Result) * 100m, 2);
    }
}
