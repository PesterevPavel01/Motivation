using Microsoft.Extensions.Options;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.KpiComplexityCalculator.Models;

namespace Motivation.BasketComplexityKpiCalculator;

public sealed class ComplexityCalculationConfigurations : IComplexityCalculationConfigurations
{
    private readonly ComplexitySettings _settings;
    private readonly IHierarchyService _hierarchyService;
    private readonly Dictionary<string, int> _groupNumberMap;
    private readonly Dictionary<string, decimal> _correctionCoefficients;

    public ComplexityCalculationConfigurations(
        IOptions<ComplexitySettings> options,
        IHierarchyService hierarchyService)
    {
        _settings = options.Value;
        _hierarchyService = hierarchyService;
        _groupNumberMap = BuildGroupNumberMap(_settings.Groups);
        _correctionCoefficients = BuildCorrectionCoefficients(_settings.CorrectionCoefficients);
    }

    public int MinUniqueGroups => _settings.MinUniqueGroups;
    public decimal MinRatio => _settings.MinRatio;
    public int AmountExcludedFromNumberParam => _settings.AmountExcludedFromNumberParam;
    public List<int> ExcludedNumberParams => _settings.ExcludedNumberParams;
    public bool IncludeZeroAmountProducts => _settings.IncludeZeroAmountProducts;
    public Dictionary<string, int> GroupNumberMap => _groupNumberMap;

    public decimal GetCorrectionCoefficientByProduct(ProductDto product)
    {
        if (product is null)
            return 1.0m;

        var hierarchyCodes = _hierarchyService.GetProductGroupHierarchy(product);

        foreach (var code in hierarchyCodes)
        {
            if (string.IsNullOrWhiteSpace(code))
                continue;

            if (_correctionCoefficients.TryGetValue(code, out var coefficient))
                return coefficient > 0 ? coefficient : 1.0m;
        }

        return 1.0m;
    }

    public int? FindNumberParamForProduct(ProductDto product)
    {
        if (product?.Code is null)
            return null;

        var hierarchyCodes = _hierarchyService.GetProductGroupHierarchy(product);

        foreach (var code in hierarchyCodes)
        {
            if (string.IsNullOrWhiteSpace(code))
                continue;

            if (_groupNumberMap.TryGetValue(code, out var numberParam))
                return numberParam;
        }

        return null;
    }

    private static Dictionary<string, int> BuildGroupNumberMap(IEnumerable<ComplexityGroup>? groups)
    {
        return (groups ?? [])
            .Where(g => !string.IsNullOrWhiteSpace(g.ProductCode))
            .DistinctBy(g => g.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.ProductCode, g => g.NumberParam, StringComparer.OrdinalIgnoreCase);
    }

    private static Dictionary<string, decimal> BuildCorrectionCoefficients(
        IEnumerable<Models.CorrectionCoefficient>? coefficients)
    {
        return (coefficients ?? [])
            .Where(c => !string.IsNullOrWhiteSpace(c.ProductCode))
            .DistinctBy(c => c.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(c => c.ProductCode, c => c.Value, StringComparer.OrdinalIgnoreCase);
    }
}
