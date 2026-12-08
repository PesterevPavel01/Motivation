using Microsoft.Extensions.DependencyInjection;
using Motivation.KpiExternalSourceCalculator.Interfaces;
using Motivation.KpiMySqlProviders.Providers;

namespace Motivation.KpiMySqlProviders.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddMySqlKpiProviders(this IServiceCollection source)
    {
        source.AddScoped<IExternalKpiDataProvider, FacadesResponsibleProvider>();
    }
}
