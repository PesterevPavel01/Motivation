using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator.Filters;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.BasketComplexityKpiCalculator;

public sealed class ComplexityKpiQueryBuilder : BaseKpiQueryBuilder<CustomerTransactionDto>, IComplexityKpiQueryBuilder
{
    public ComplexityKpiQueryBuilder(
        ITransactionDataProvider<CustomerTransactionDto> dataProvider,
        IEnumerable<IFilter<CustomerTransactionDto>> filters,
        ComplexityMasterCustomerManagerFilter masterManagerFilter,
        ComplexityMasterCustomerFilter masterCustomerFilter)
        : base(dataProvider, ComposeFilters(filters, masterManagerFilter, masterCustomerFilter))
    {
    }

    private static IEnumerable<IFilter<CustomerTransactionDto>> ComposeFilters(
        IEnumerable<IFilter<CustomerTransactionDto>> filters,
        ComplexityMasterCustomerManagerFilter masterManagerFilter,
        ComplexityMasterCustomerFilter masterCustomerFilter)
    {
        var baseFilters = filters.Where(f =>
            f.FilterType != KpiFilterType.CustomerResponsible &&
            f.FilterType != KpiFilterType.Customer);

        return baseFilters
            .Append(masterManagerFilter)
            .Append(masterCustomerFilter)
            .ToList();
    }
}
