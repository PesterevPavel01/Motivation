using Motivation.Contracts.Dto;

namespace Motivation.KpiCalculator.Core.Filters;

internal sealed class IncludeExcludeSet
{
    private readonly HashSet<string> _include;
    private readonly HashSet<string> _exclude;

    private IncludeExcludeSet(HashSet<string> include, HashSet<string> exclude)
    {
        _include = include;
        _exclude = exclude;
    }

    public bool IsEmpty => _include.Count == 0 && _exclude.Count == 0;

    public static IncludeExcludeSet Empty { get; } = new([], []);

    public static IncludeExcludeSet FromFilters(IEnumerable<KpiFilterDto>? filters)
    {
        if (filters is null)
            return Empty;

        var list = filters.Where(x => !string.IsNullOrWhiteSpace(x.Title)).ToList();
        if (list.Count == 0)
            return Empty;

        var include = list.Where(x => x.Include).Select(x => x.Title).ToHashSet();
        var exclude = list.Where(x => !x.Include).Select(x => x.Title).ToHashSet();
        return new IncludeExcludeSet(include, exclude);
    }

    public bool IsSatisfiedBy(string? value)
    {
        if (IsEmpty)
            return true;

        if (value is null)
            return _include.Count == 0;

        if (_include.Count > 0 && !_include.Contains(value))
            return false;

        if (_exclude.Count > 0 && _exclude.Contains(value))
            return false;

        return true;
    }
}
