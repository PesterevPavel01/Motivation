using Microsoft.Extensions.DependencyInjection;
using Motivation.Contracts.Interfaces;

namespace Motivation.KpiExternalSourceCalculator.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddExternalSourceKpiCalculator(this IServiceCollection source)
    {
        source.AddTransient<ICalculator, ExternalSourceKpiCalculator>();
    }
}
