using Calabonga.OperationResults;
using Microsoft.Extensions.Logging;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.BasketComplexityKpiCalculator.Models;

namespace Motivation.BasketComplexityKpiCalculator.Mappers;

public class ComplexityItemsMapper
{
    private readonly ILogger<ComplexityItemsMapper> _logger;

    public ComplexityItemsMapper(
        ILogger<ComplexityItemsMapper> logger)
    {
        _logger = logger;
    }

    public Operation<List<ComplexityCustomerProductItem>, string> FromTransactionModels(
        IEnumerable<CustomerTransactionDto> transactions,
        IComplexityCalculationConfigurations configurations)
    {
        if (transactions is null)
            return new List<ComplexityCustomerProductItem>();

        var transactionList = transactions.ToList();
        var complexityParamByProductCache = BuildComplexityParamByProductCache(
            transactionList,
            configurations.FindNumberParamForProduct);

        var items = transactionList
            .Where(t => t.Customer is not null && !string.IsNullOrWhiteSpace(GetEffectiveMasterCode(t.Customer)))
            .SelectMany(t => (t.TransactionProducts ?? [])
                .Where(p => p.Product?.Code is not null)
                .Select(p => CreateComplexityItem(t, p, complexityParamByProductCache, configurations)))
            .ToList();

        if (items.Count == 0)
            _logger.LogWarning("No complexity items created.");

        return items;
    }

    private static ComplexityCustomerProductItem CreateComplexityItem(
        CustomerTransactionDto transaction,
        TransactionProductDto product,
        Dictionary<string, int> paramCache,
        IComplexityCalculationConfigurations configurations)
    {
        var productEntity = product.Product!;
        var numberParam = paramCache.GetValueOrDefault(productEntity.Code, 0);
        var denominatorAmount = product.Amount / configurations.GetCorrectionCoefficientByProduct(productEntity);
        var isZeroSale = configurations.IncludeZeroAmountProducts && product.Amount == 0 && IsSaleTransaction(transaction.Type);
        var effectiveSaleAmount = isZeroSale ? 1m : denominatorAmount;

        return new ComplexityCustomerProductItem
        {
            NumberParam = numberParam,
            Quantity = isZeroSale ? 1m : product.Quantity,
            DenominatorAmount = denominatorAmount,
            NumeratorAmount = numberParam >= configurations.AmountExcludedFromNumberParam ? 0m : effectiveSaleAmount,
            HasPositiveSale = effectiveSaleAmount > 0,
            EffectiveMasterCode = GetEffectiveMasterCode(transaction.Customer!),
            Customer = transaction.Customer!,
            Product = productEntity,
            TransactionCode = transaction.Code ?? string.Empty
        };
    }

    private static string GetEffectiveMasterCode(CustomerDto customer) =>
        (!string.IsNullOrWhiteSpace(customer.MasterCustomer?.Code) ? customer.MasterCustomer : customer).Code;

    private static bool IsSaleTransaction(string? transactionType)
    {
        return string.Equals(transactionType, "Sale", StringComparison.OrdinalIgnoreCase)
            || string.Equals(transactionType, "Реализация", StringComparison.OrdinalIgnoreCase);
    }

    private static Dictionary<string, int> BuildComplexityParamByProductCache(
        IEnumerable<CustomerTransactionDto> transactions,
        Func<ProductDto, int?> findNumberParamForProduct)
    {
        var cache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        var allProducts = transactions
            .SelectMany(t => t.TransactionProducts ?? [])
            .Select(p => p.Product)
            .Where(p => p?.Code is not null)
            .DistinctBy(p => p!.Code, StringComparer.OrdinalIgnoreCase);

        foreach (var product in allProducts)
        {
            var numberParam = findNumberParamForProduct(product!);
            if (numberParam.HasValue)
                cache[product!.Code] = numberParam.Value;
        }

        return cache;
    }
}