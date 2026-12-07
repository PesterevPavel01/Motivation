using Microsoft.Extensions.DependencyInjection;
using Motivation.Contracts.Interfaces;

namespace Motivation.KpiCompanyShareCalculator.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddCompanyShareKpiCalculator(this IServiceCollection source)
    {
        source.AddTransient<ICalculator, CompanyShareKpiCalculator>();
        source.AddScoped<CompanyShareKpiQueryBuilder>();
    }
}
