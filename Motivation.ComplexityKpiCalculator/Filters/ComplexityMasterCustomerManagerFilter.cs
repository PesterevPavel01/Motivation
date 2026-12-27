using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.BasketComplexityKpiCalculator.Filters;

public sealed class ComplexityMasterCustomerManagerFilter : IFilter<CustomerTransactionDto>
{
    private HashSet<string> _include = [];
    private HashSet<string> _exclude = [];

    public int Index => 0;

    public KpiFilterType FilterType => KpiFilterType.CustomerResponsible;

    public void Initialize(IEnumerable<KpiFilterDto> filters)
    {
        if (filters is null)
        {
            _include = [];
            _exclude = [];
            return;
        }

        var validFilters = filters
            .Where(x => !string.IsNullOrWhiteSpace(x.Title))
            .ToList();

        _include = validFilters.Where(x => x.Include).Select(x => x.Title).ToHashSet();
        _exclude = validFilters.Where(x => !x.Include).Select(x => x.Title).ToHashSet();
    }

    public IEnumerable<CustomerTransactionDto> Apply(IEnumerable<CustomerTransactionDto> models)
    {
        if (IsEmpty)
            return models;

        return models
            .Where(IsSatisfiedBy)
            .ToList();
    }

    public bool IsSatisfiedBy(CustomerTransactionDto entity)
    {
        if (entity is null)
            return false;

        if (IsEmpty)
            return true;

        var effectiveMaster = !string.IsNullOrWhiteSpace(entity.Customer?.MasterCustomer?.Code)
            ? entity.Customer.MasterCustomer
            : entity.Customer;
        var manager = effectiveMaster?.Manager;

        if (manager is null)
            return _include.Count == 0;

        if (_include.Count > 0 && !_include.Contains(manager))
            return false;

        if (_exclude.Count > 0 && _exclude.Contains(manager))
            return false;

        return true;
    }

    private bool IsEmpty => _include.Count == 0 && _exclude.Count == 0;
}
