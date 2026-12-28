using Microsoft.Extensions.DependencyInjection;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Interfaces;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.ReceivablesKpiCalculator.Filters;
using Motivation.ReceivablesKpiCalculator.Interfaces;
using Motivation.ReceivablesKpiCalculator.Providers;
using Motivation.ReceivablesKpiCalculator.Services;
using Motivation.ReceivablesKpiCalculator.Strategies;

namespace Motivation.ReceivablesKpiCalculator.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddReceivablesKpiCalculator(this IServiceCollection source)
    {
        source.AddTransient<ICalculator, ReceivablesKpiCalculator>();
        source.AddTransient<IKpiQueryBuilder<ReceivableDto>, ReceivableKpiQueryBuilder>();
        source.AddTransient<IReceivablesBalanceAggregator, ReceivablesBalanceAggregator>();
        source.AddScoped<ITransactionDataProvider<ReceivableDto>, ReceivablesDataProvider>();
        source.AddTransient<IFilter<ReceivableDto>, ReceivablesCustomerFilter>();
        source.AddTransient<IFilter<ReceivableDto>, ReceivablesCompanyFilter>();
        source.AddTransient<IFilter<ReceivableDto>, ReceivablesCustomerManagerFilter>();
        source.AddTransient<ICalculationStrategy<ReceivableDto>, AmountReceivableCalculationStrategy>();
    }
}
