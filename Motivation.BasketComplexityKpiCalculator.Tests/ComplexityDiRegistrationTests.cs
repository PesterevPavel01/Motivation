using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator.Filters;
using Motivation.BasketComplexityKpiCalculator.Interfaces;
using Motivation.BasketComplexityKpiCalculator.Tests.Support;
using Motivation.Contracts.Interfaces;
using Motivation.KpiCalculator.Core.Extensions;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.KpiComplexityCalculator;
using Motivation.KpiComplexityCalculator.Extensions;
using Motivation.KpiComplexityCalculator.Models;

namespace Motivation.BasketComplexityKpiCalculator.Tests;

public sealed class ComplexityDiRegistrationTests
{
    [Fact]
    public void Complexity_di_registration_isolates_custom_filters_from_shared_pipeline()
    {
        var services = BuildConfiguredServices();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var sharedFilters = scope.ServiceProvider.GetServices<IFilter<CustomerTransactionDto>>().ToList();

        Assert.DoesNotContain(sharedFilters, f => f is ComplexityMasterCustomerManagerFilter);
        Assert.DoesNotContain(sharedFilters, f => f is ComplexityMasterCustomerFilter);
    }

    [Fact]
    public void Complexity_di_registration_resolves_calculator_and_isolated_query_builder()
    {
        var services = BuildConfiguredServices();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var calculators = scope.ServiceProvider.GetServices<ICalculator>().ToList();
        var queryBuilder = scope.ServiceProvider.GetRequiredService<IComplexityKpiQueryBuilder>();

        Assert.Contains(calculators, c => c is ComplexityKpiCalculator);
        Assert.IsType<ComplexityKpiQueryBuilder>(queryBuilder);
    }

    private static ServiceCollection BuildConfiguredServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.Configure<ComplexitySettings>(settings =>
        {
            var defaults = ComplexityTestHarness.CreateDefaultSettings();
            settings.MinUniqueGroups = defaults.MinUniqueGroups;
            settings.MinRatio = defaults.MinRatio;
            settings.IncludeZeroAmountProducts = defaults.IncludeZeroAmountProducts;
            settings.AmountExcludedFromNumberParam = defaults.AmountExcludedFromNumberParam;
            settings.Groups = defaults.Groups;
        });
        services.AddKpiCalculator();
        services.AddComplexityKpiCalculator();
        services.Replace(ServiceDescriptor.Scoped<ITransactionDataProvider<CustomerTransactionDto>>(
            _ => new StubTransactionDataProvider([])));
        return services;
    }
}
