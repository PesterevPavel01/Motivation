using Microsoft.Extensions.Logging;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.KpiCalculator.Core.Enums;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCalculator.Core.Services;

public sealed class SalesCalculationStrategyResolver : ISalesCalculationStrategyResolver
{
    private readonly IEnumerable<ICalculationStrategy<CustomerTransactionDto>> _strategies;
    private readonly ILogger<SalesCalculationStrategyResolver> _logger;

    public SalesCalculationStrategyResolver(
        IEnumerable<ICalculationStrategy<CustomerTransactionDto>> strategies,
        ILogger<SalesCalculationStrategyResolver> logger)
    {
        _strategies = strategies;
        _logger = logger;
    }

    public ICalculationStrategy<CustomerTransactionDto>? Resolve(MeasurementUnitDto measurementUnit)
    {
        var strategyType = measurementUnit.Title switch
        {
            "шт." => CalculationStrategyType.SalesQuantity,
            _ => CalculationStrategyType.SalesAmount
        };

        var strategy = _strategies.FirstOrDefault(x => x.StrategyType == strategyType);
        if (strategy is null)
        {
            _logger.LogError("Strategy for {StrategyType} not found!", strategyType);
        }

        return strategy;
    }
}
