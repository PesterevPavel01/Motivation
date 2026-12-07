using Microsoft.Extensions.Logging;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core;
using Motivation.KpiCalculator.Core.Enums;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiSalesCalculator;
public sealed class SalesKpiCalculator : BaseKpiCalculator<CustomerTransactionDto>
{
    private readonly ISalesCalculationStrategyResolver _strategyResolver;

    public SalesKpiCalculator(
        IKpiQueryBuilder<CustomerTransactionDto> queryBuilder,
        ISalesCalculationStrategyResolver strategyResolver,
        ILogger<SalesKpiCalculator> logger,
        IEnumerable<IKpiResultCalculationStrategy> resultStrategies)
        : base(queryBuilder, logger, resultStrategies)
    {
        _strategyResolver = strategyResolver;
    }

    public override KpiType KpiType => KpiType.Sales;

    public override ICalculationStrategy<CustomerTransactionDto>? GetStrategy(KpiCalculationTask task)
        => _strategyResolver.Resolve(task.MeasurementUnit);
}