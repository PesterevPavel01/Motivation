using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.ReceivablesKpiCalculator.Helpers;
using Motivation.ReceivablesKpiCalculator.Interfaces;

namespace Motivation.ReceivablesKpiCalculator.Services;

public sealed class ReceivablesBalanceAggregator : IReceivablesBalanceAggregator
{
    public IEnumerable<ReceivableDto> AggregateDebtors(IEnumerable<ReceivableDto> transactions)
    {
        ArgumentNullException.ThrowIfNull(transactions);

        var result = new List<ReceivableDto>();
        var grouped = transactions
            .Select(item => new { Item = item, EffectiveMaster = EffectiveMasterCustomerResolver.Resolve(item.Customer) })
            .Where(x => x.EffectiveMaster is not null)
            .GroupBy(x => x.EffectiveMaster!.Code.Trim(), StringComparer.OrdinalIgnoreCase);

        foreach (var group in grouped)
        {
            var totalAmount = group.Sum(x => x.Item.Amount);
            if (totalAmount >= 0m)
                continue;

            var first = group.First();
            result.Add(new ReceivableDto
            {
                Customer = first.EffectiveMaster!,
                Amount = totalAmount,
                AsOfDate = first.Item.AsOfDate,
                Company = first.Item.Company
            });
        }

        return result;
    }
}
