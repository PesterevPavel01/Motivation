using Calabonga.OperationResults;
using Microsoft.Extensions.Logging;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.BasketComplexityKpiCalculator.Mappers;
using Motivation.Contracts.Dto;
using Motivation.KpiCalculator.Core.Enums;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.BasketComplexityKpiCalculator.Strategies;

public class ComplexityCalculationStrategy : ICalculationStrategy<CustomerTransactionDto>
{
    private readonly ComplexityItemsMapper _complexityItemsMapper;
    private readonly IComplexityCalculateProcessor _complexityCalculateProcessor;
    private readonly ILogger<ComplexityCalculationStrategy> _logger;
    private readonly IComplexityCalculationConfigurations _configurations;

    public CalculationStrategyType StrategyType => CalculationStrategyType.Complexity;

    public ComplexityCalculationStrategy(
        ComplexityItemsMapper itemsBuilder,
        IComplexityCalculateProcessor complexityCalculateProcessor,
        ILogger<ComplexityCalculationStrategy> logger,
        IComplexityCalculationConfigurations configurations)
    {
        _complexityItemsMapper = itemsBuilder;
        _complexityCalculateProcessor = complexityCalculateProcessor;
        _logger = logger;
        _configurations = configurations;
    }

    public Operation<decimal, string> Calculate(
        IEnumerable<CustomerTransactionDto> transactions,
        MeasurementUnitDto measurementUnit)
    {
        if (transactions is null || !transactions.Any())
            return 0;

        var itemsResult = _complexityItemsMapper.FromTransactionModels(transactions, _configurations);
        if (!itemsResult.Ok)
            return Operation.Error(itemsResult.Error);

        if (itemsResult.Result.Count == 0)
            return 0;

        var result = _complexityCalculateProcessor.Process(itemsResult.Result, _configurations);

        _logger.LogInformation("Complexity calculation completed. Successful clients: {Count}", result);
        return result;
    }
}