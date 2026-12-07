using Motivation.AnalyticsCore.Application.Mappers;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCalculator.Core.Filters;

public class CustomerTransactionProductResponsibleFilter : IFilter<CustomerTransactionDto>
{
    private IncludeExcludeSet _purchasers = null!;

    public CustomerTransactionProductResponsibleFilter()
    { }

    public int Index => 4;

    public KpiFilterType FilterType => KpiFilterType.ProductResponsible;

    public IEnumerable<CustomerTransactionDto> Apply(IEnumerable<CustomerTransactionDto> models)
    {
        if (_purchasers is null)
            throw new ArgumentNullException("Purchasers is null!");

        if (_purchasers.IsEmpty)
            return models;

        return models
            .Select(x => x.ToDto(IsSatisfiedBy))
            .Where(x => x.TransactionProducts.Any())
            .ToList();
    }

    public void Initialize(IEnumerable<KpiFilterDto> filters)
    {
        _purchasers = IncludeExcludeSet.FromFilters(filters);
    }

    private bool IsSatisfiedBy(TransactionProductDto model)
        => _purchasers.IsSatisfiedBy(model.Product?.Purchaser);
}
