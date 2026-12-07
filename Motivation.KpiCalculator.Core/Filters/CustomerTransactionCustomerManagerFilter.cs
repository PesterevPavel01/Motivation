using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCalculator.Core.Filters;

public class CustomerTransactionCustomerManagerFilter : IFilter<CustomerTransactionDto>
{
    private IncludeExcludeSet _managers = null!;

    public CustomerTransactionCustomerManagerFilter(){}

    public int Index => 0;

    public KpiFilterType FilterType => KpiFilterType.CustomerResponsible;

    public IEnumerable<CustomerTransactionDto> Apply(IEnumerable<CustomerTransactionDto> models)
    {
        if (_managers is null)
            throw new ArgumentNullException("Managers is null!");

        if (_managers.IsEmpty)
            return models;

        return models
            .Where(IsSatisfiedBy)
            .ToList();
    }

    public void Initialize(IEnumerable<KpiFilterDto> filters)
    {
        _managers = IncludeExcludeSet.FromFilters(filters);
    }

    public bool IsSatisfiedBy(CustomerTransactionDto entity)
    {
        if (_managers is null || _managers.IsEmpty)
            return true;

        return _managers.IsSatisfiedBy(entity.Customer?.Manager);
    }
}