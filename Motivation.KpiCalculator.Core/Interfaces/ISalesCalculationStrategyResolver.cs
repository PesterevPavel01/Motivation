using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;

namespace Motivation.KpiCalculator.Core.Interfaces;

public interface ISalesCalculationStrategyResolver
{
    ICalculationStrategy<CustomerTransactionDto>? Resolve(MeasurementUnitDto measurementUnit);
}
