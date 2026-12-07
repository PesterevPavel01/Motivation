using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.KpiCalculator.Core;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiCompanyShareCalculator;

public sealed class CompanyShareKpiQueryBuilder : BaseKpiQueryBuilder<CustomerTransactionDto>
{
    public CompanyShareKpiQueryBuilder(
        ITransactionDataProvider<CustomerTransactionDto> dataProvider,
        IEnumerable<IFilter<CustomerTransactionDto>> specifications)
        : base(dataProvider, specifications)
    {
    }
}
