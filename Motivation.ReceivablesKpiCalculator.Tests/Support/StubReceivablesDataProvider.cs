using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.ReceivablesKpiCalculator.Tests.Support;

public sealed class StubReceivablesDataProvider : ITransactionDataProvider<ReceivableDto>
{
    private readonly IReadOnlyList<ReceivableDto> _items;

    public StubReceivablesDataProvider(IEnumerable<ReceivableDto> items)
    {
        _items = items.ToList();
    }

    public Task<IEnumerable<ReceivableDto>> GetTransactionsAsync(
        DateTime periodFrom,
        DateTime periodTo,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IEnumerable<ReceivableDto>>(_items);
    }
}
