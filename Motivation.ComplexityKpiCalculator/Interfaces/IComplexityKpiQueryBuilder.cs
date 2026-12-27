using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.BasketComplexityKpiCalculator.Interfaces;

public interface IComplexityKpiQueryBuilder : IKpiQueryBuilder<CustomerTransactionDto>
{
}
