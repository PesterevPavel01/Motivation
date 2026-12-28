using Motivation.AnalyticsCore.Contracts.Models;

namespace Motivation.ReceivablesKpiCalculator.Interfaces;

public interface IReceivablesBalanceAggregator
{
    IEnumerable<ReceivableDto> AggregateDebtors(IEnumerable<ReceivableDto> transactions);
}
