using Microsoft.Extensions.DependencyInjection;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator;
using Motivation.BasketComplexityKpiCalculator.Filters;
using Motivation.BasketComplexityKpiCalculator.Mappers;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.BasketComplexityKpiCalculator.Strategies;
using Motivation.Contracts.Interfaces;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.KpiComplexityCalculator.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddComplexityKpiCalculator(this IServiceCollection source)
    {
        source.AddTransient<ICalculator, ComplexityKpiCalculator>();
        source.AddTransient<ICalculationStrategy<CustomerTransactionDto>, ComplexityCalculationStrategy>();
        source.AddScoped<IComplexityCalculationConfigurations, ComplexityCalculationConfigurations>();
        source.AddScoped<ComplexityMasterCustomerManagerFilter>();
        source.AddScoped<ComplexityMasterCustomerFilter>();
        source.AddScoped<IComplexityKpiQueryBuilder, ComplexityKpiQueryBuilder>();
        source.AddScoped<ComplexityItemsMapper>();
        source.AddScoped<IComplexityCalculateProcessor, ComplexityCalculateProcessor>();
    }
}
