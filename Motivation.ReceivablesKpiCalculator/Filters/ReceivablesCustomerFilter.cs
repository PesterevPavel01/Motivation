using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.ReceivablesKpiCalculator.Helpers;

namespace Motivation.ReceivablesKpiCalculator.Filters;

public sealed class ReceivablesCustomerFilter : IFilter<ReceivableDto>
{
    private HashSet<string> _includeCodes = [];
    private HashSet<string> _excludeCodes = [];
    private readonly IHierarchyService _hierarchyService;

    public ReceivablesCustomerFilter(IHierarchyService hierarchyService)
    {
        _hierarchyService = hierarchyService;
    }

    public int Index => 1;
    public KpiFilterType FilterType => KpiFilterType.Customer;

    public void Initialize(IEnumerable<KpiFilterDto> filters)
    {
        if (filters is null)
        {
            _includeCodes = [];
            _excludeCodes = [];
            return;
        }

        var validFilters = filters
            .Where(x => !string.IsNullOrWhiteSpace(x.Title))
            .ToList();

        _includeCodes = validFilters
            .Where(x => x.Include)
            .Select(x => x.Title.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        _excludeCodes = validFilters
            .Where(x => !x.Include)
            .Select(x => x.Title.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<ReceivableDto> Apply(IEnumerable<ReceivableDto> models)
    {
        if (_includeCodes.Count == 0 && _excludeCodes.Count == 0)
            return models;

        return models
            .Where(IsSatisfiedBy)
            .ToList();
    }

    public bool IsSatisfiedBy(ReceivableDto entity)
    {
        if (_includeCodes.Count == 0 && _excludeCodes.Count == 0)
            return true;

        var effectiveMaster = EffectiveMasterCustomerResolver.Resolve(entity?.Customer);
        if (effectiveMaster is null)
            return _includeCodes.Count == 0;

        var customerCodes = _hierarchyService
            .GetCustomerGroupHierarchy(effectiveMaster)
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (_includeCodes.Count > 0 && !customerCodes.Overlaps(_includeCodes))
            return false;

        if (_excludeCodes.Count > 0 && customerCodes.Overlaps(_excludeCodes))
            return false;

        return true;
    }
}
