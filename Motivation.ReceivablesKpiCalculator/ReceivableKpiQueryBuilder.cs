using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.ReceivablesKpiCalculator.Interfaces;

namespace Motivation.ReceivablesKpiCalculator;

public sealed class ReceivableKpiQueryBuilder : IKpiQueryBuilder<ReceivableDto>
{
    private readonly ITransactionDataProvider<ReceivableDto> _dataProvider;
    private readonly IReceivablesBalanceAggregator _balanceAggregator;
    private readonly IReadOnlyList<IFilter<ReceivableDto>> _filters;

    private DateTime _periodFrom;
    private DateTime _periodTo;

    public ReceivableKpiQueryBuilder(
        ITransactionDataProvider<ReceivableDto> dataProvider,
        IReceivablesBalanceAggregator balanceAggregator,
        IEnumerable<IFilter<ReceivableDto>> filters)
    {
        _dataProvider = dataProvider;
        _balanceAggregator = balanceAggregator;
        _filters = filters.OrderBy(x => x.Index).ToList();
    }

    public IKpiQueryBuilder<ReceivableDto> SetPeriod(DateTime from, DateTime to)
    {
        _periodFrom = from;
        _periodTo = to;
        return this;
    }

    public IKpiQueryBuilder<ReceivableDto> InitializeFilters(IEnumerable<KpiFilterDto> filters)
    {
        var filterList = filters?.ToList() ?? [];

        foreach (var filter in _filters)
        {
            var matching = filterList.Count == 0
                ? []
                : filterList.Where(x => x.Type == filter.FilterType).ToList();
            filter.Initialize(matching);
        }

        return this;
    }

    public async Task<KpiQueryResult<ReceivableDto>> BuildAsync(CancellationToken cancellationToken = default)
    {
        var transactions = await _dataProvider.GetTransactionsAsync(
            _periodFrom,
            _periodTo,
            cancellationToken);

        var companyFiltered = ApplyFilters(transactions, filter => filter.FilterType == KpiFilterType.Company);
        var aggregatedDebtors = _balanceAggregator.AggregateDebtors(companyFiltered);
        var result = ApplyFilters(aggregatedDebtors, filter => filter.FilterType != KpiFilterType.Company);

        return new KpiQueryResult<ReceivableDto>
        {
            Transactions = result
        };
    }

    private IEnumerable<ReceivableDto> ApplyFilters(
        IEnumerable<ReceivableDto> transactions,
        Func<IFilter<ReceivableDto>, bool> predicate)
    {
        var result = transactions;

        foreach (var filter in _filters.Where(predicate))
        {
            result = filter.Apply(result);
        }

        return result;
    }
}
