using Microsoft.Extensions.Logging;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.BasketComplexityKpiCalculator.Models;

namespace Motivation.BasketComplexityKpiCalculator;

public class ComplexityCalculateProcessor : IComplexityCalculateProcessor
{
    private readonly ILogger<ComplexityCalculateProcessor> _logger;

    public ComplexityCalculateProcessor(ILogger<ComplexityCalculateProcessor> logger)
    {
        _logger = logger;
    }

    public decimal Process(
        List<ComplexityCustomerProductItem> items,
        IComplexityCalculationConfigurations complexityCalculationConfigurations)
    {
        if (items is null || items.Count == 0)
            return 0;

        var groupedByProductAndCustomer = GroupByProductAndCustomer(items);
        var groupedByMasterAndParam = GroupByMasterAndParam(groupedByProductAndCustomer);
        var totalsByMaster = CalculateTotalsByMaster(items);

        return CalculateSuccessRate(
            groupedByMasterAndParam,
            totalsByMaster,
            complexityCalculationConfigurations);
    }

    private static List<ProductCustomerGroup> GroupByProductAndCustomer(List<ComplexityCustomerProductItem> items)
    {
        return items
            .Where(x => x.NumberParam != 0)
            .GroupBy(x => new
            {
                ProductCode = x.Product.Code,
                CustomerCode = x.Customer.Code,
                x.EffectiveMasterCode,
                x.NumberParam
            })
            .Select(g => new ProductCustomerGroup
            {
                ProductCode = g.Key.ProductCode,
                CustomerCode = g.Key.CustomerCode,
                EffectiveMasterCode = g.Key.EffectiveMasterCode,
                NumberParam = g.Key.NumberParam,
                TotalQuantity = g.Sum(x => x.Quantity),
                TotalNumeratorAmount = g.Sum(x => x.NumeratorAmount),
                HasPositiveSale = g.Any(x => x.HasPositiveSale),
                Customer = g.First().Customer,
                Product = g.First().Product
            })
            .ToList();
    }

    private static List<MasterParamGroup> GroupByMasterAndParam(List<ProductCustomerGroup> groups)
    {
        return groups
            .GroupBy(x => new { MasterCode = x.EffectiveMasterCode, x.NumberParam })
            .Select(g => new MasterParamGroup
            {
                MasterCode = g.Key.MasterCode,
                NumberParam = g.Key.NumberParam,
                TotalQuantity = g.Sum(x => x.TotalQuantity),
                TotalNumeratorAmount = g.Sum(x => x.TotalNumeratorAmount),
                HasPositiveSale = g.Any(x => x.HasPositiveSale)
            })
            .ToList();
    }

    private static Dictionary<string, decimal> CalculateTotalsByMaster(List<ComplexityCustomerProductItem> items)
    {
        return items
            .GroupBy(x => x.EffectiveMasterCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => x.DenominatorAmount),
                StringComparer.OrdinalIgnoreCase);
    }

    private static decimal CalculateSuccessRate(
        List<MasterParamGroup> masterGroups,
        Dictionary<string, decimal> totalsByMaster,
        IComplexityCalculationConfigurations configurations)
    {
        var excludedNumberParams = (configurations.ExcludedNumberParams ?? []).ToHashSet();

        return masterGroups
            .GroupBy(x => x.MasterCode, StringComparer.OrdinalIgnoreCase)
            .Select(g => EvaluateMasterResult(g, totalsByMaster, excludedNumberParams, configurations))
            .Count(x => x.IsSuccess);
    }

    private static ComplexityResult EvaluateMasterResult(
        IGrouping<string, MasterParamGroup> masterGroup,
        Dictionary<string, decimal> totalsByMaster,
        HashSet<int> excludedNumberParams,
        IComplexityCalculationConfigurations configurations)
    {
        var sumNumberParams = masterGroup
            .Where(x => x.HasPositiveSale && !excludedNumberParams.Contains(x.NumberParam))
            .Sum(x => x.NumberParam);
        var filteredAmount = masterGroup
            .Where(x => !excludedNumberParams.Contains(x.NumberParam))
            .Sum(x => x.TotalNumeratorAmount);
        var totalAmount = totalsByMaster.GetValueOrDefault(masterGroup.Key, 0m);
        var ratio = totalAmount > 0 ? filteredAmount / totalAmount : 0m;
        var isSuccess = totalAmount > 0
            && sumNumberParams == configurations.MinUniqueGroups
            && ratio >= configurations.MinRatio;

        return new ComplexityResult
        {
            MasterCode = masterGroup.Key,
            SumNumberParams = sumNumberParams,
            FilteredAmount = filteredAmount,
            TotalAmount = totalAmount,
            Ratio = ratio,
            IsSuccess = isSuccess
        };
    }
}