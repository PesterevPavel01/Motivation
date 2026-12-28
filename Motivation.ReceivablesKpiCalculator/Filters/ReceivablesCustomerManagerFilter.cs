using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.ReceivablesKpiCalculator.Helpers;

namespace Motivation.ReceivablesKpiCalculator.Filters;

public sealed class ReceivablesCustomerManagerFilter : IFilter<ReceivableDto>
{
    private HashSet<string> _include = [];
    private HashSet<string> _exclude = [];

    public int Index => 2;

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

        _include = validFilters
            .Where(x => x.Include)
            .Select(x => x.Title.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        _exclude = validFilters
            .Where(x => !x.Include)
            .Select(x => x.Title.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<ReceivableDto> Apply(IEnumerable<ReceivableDto> models)
    {
        if (_include.Count == 0 && _exclude.Count == 0)
            return models;

        return models
            .Where(IsSatisfiedBy)
            .ToList();
    }

    public bool IsSatisfiedBy(ReceivableDto entity)
    {
        if (entity is null)
            return false;

        if (_include.Count == 0 && _exclude.Count == 0)
            return true;

        var effectiveMaster = EffectiveMasterCustomerResolver.Resolve(entity.Customer);
        var manager = effectiveMaster?.Manager?.Trim();

        if (string.IsNullOrWhiteSpace(manager))
            return _include.Count == 0;

        if (_include.Count > 0 && !_include.Contains(manager))
            return false;

        if (_exclude.Count > 0 && _exclude.Contains(manager))
            return false;

        return true;
    }
}