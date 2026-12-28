using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.ReceivablesKpiCalculator.Filters;

public sealed class ReceivablesCompanyFilter : IFilter<ReceivableDto>
{
    private HashSet<string> _includeCodes = [];
    private HashSet<string> _excludeCodes = [];

    public int Index => 0;
    public KpiFilterType FilterType => KpiFilterType.Company;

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
        var code = entity?.Company?.Code?.Trim();
        if (string.IsNullOrWhiteSpace(code))
            return _includeCodes.Count == 0;

        if (_includeCodes.Count > 0 && !_includeCodes.Contains(code))
            return false;

        if (_excludeCodes.Count > 0 && _excludeCodes.Contains(code))
            return false;

        return true;
    }
}