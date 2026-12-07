using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.KpiCalculator.Core.Interfaces;
using System.Linq.Expressions;
using Motivation.Domain.Enum;

namespace Motivation.KpiCalculator.Core.Filters;

public class CustomerTransactionResponsibleFilter : IFilter<CustomerTransactionDto>
{
    private IncludeExcludeSet _responsibles = IncludeExcludeSet.Empty;

    public CustomerTransactionResponsibleFilter(){}

    public Expression<Func<CustomerTransactionDto, bool>> Criteria =>
        ct => IsSatisfiedBy(ct);

    public int Index => 1;

    public KpiFilterType FilterType => KpiFilterType.SalesResponsible;

    public IEnumerable<CustomerTransactionDto> Apply(IEnumerable<CustomerTransactionDto> models)
    {
        if (_responsibles.IsEmpty)
            return models;

        return models
            .Where(IsSatisfiedBy)
            .ToList();
    }

    public void Initialize(IEnumerable<KpiFilterDto> filters)
    {
        _responsibles = IncludeExcludeSet.FromFilters(filters);
    }

    public bool IsSatisfiedBy(CustomerTransactionDto model)
    {
        if (_responsibles.IsEmpty)
            return true;

        return _responsibles.IsSatisfiedBy(model.Responsible);
    }
}
