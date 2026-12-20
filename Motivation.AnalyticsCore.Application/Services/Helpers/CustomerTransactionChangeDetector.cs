using Motivation.AnalyticsCore.Application.Mappers;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.AnalyticsCore.Domain.Entities;

namespace Motivation.AnalyticsCore.Application.Services.Helpers;

public static class CustomerTransactionChangeDetector
{
    public static bool HasChanges(
        CustomerTransaction entity,
        CustomerTransactionDto model,
        Company company,
        Customer customer)
    {
        if (!CustomerTransactionTypeMapper.TryFromRussian(model.Type, out var newType))
        {
            return true;
        }

        var scalarsChanged =
            entity.Type != newType
            || entity.TotalAmount?.Value != model.Amount
            || entity.AsOfDate.Ticks != model.AsOfDate.Ticks
            || !string.Equals(entity.Responsible.Value, model.Responsible, StringComparison.Ordinal)
            || entity.Company?.Id != company.Id
            || entity.Customer?.Id != customer.Id;

        return scalarsChanged || HasProductChanges(entity.CustomerTransactionProducts, model.TransactionProducts);
    }

    private static bool HasProductChanges(
        IReadOnlyCollection<CustomerTransactionProduct> existingProducts,
        List<TransactionProductDto> incomingProducts)
    {
        if (existingProducts.Count != incomingProducts.Count)
        {
            return true;
        }

        var counts = new Dictionary<(string Code, decimal Quantity, decimal Amount), int>(existingProducts.Count);

        foreach (var item in existingProducts)
        {
            var code = item.Product?.Code?.Value?.ToUpperInvariant() ?? string.Empty;
            var key = (code, item.Quantity.Value, item.Amount.Value);
            counts[key] = counts.TryGetValue(key, out var count) ? count + 1 : 1;
        }

        foreach (var item in incomingProducts)
        {
            var code = item.Product?.Code?.ToUpperInvariant() ?? string.Empty;
            var key = (code, item.Quantity, item.Amount);
            if (!counts.TryGetValue(key, out var count) || count == 0)
            {
                return true;
            }

            counts[key] = count - 1;
        }

        return false;
    }
}