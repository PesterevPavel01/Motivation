using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Contracts.Interfaces;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Extensions;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.ReceivablesKpiCalculator.Extensions;
using Motivation.ReceivablesKpiCalculator.Interfaces;
using Motivation.ReceivablesKpiCalculator.Tests.Support;

namespace Motivation.ReceivablesKpiCalculator.Tests;

public sealed class ReceivablesDiRegistrationTests
{
    [Fact]
    public void Receivables_di_registration_resolves_calculator_and_pipeline_services_with_valid_scopes()
    {
        var services = BuildConfiguredServices([]);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();

        var calculators = scope.ServiceProvider.GetServices<ICalculator>().ToList();
        var aggregator = scope.ServiceProvider.GetRequiredService<IReceivablesBalanceAggregator>();
        var queryBuilder = scope.ServiceProvider.GetRequiredService<IKpiQueryBuilder<ReceivableDto>>();
        var filters = scope.ServiceProvider.GetServices<IFilter<ReceivableDto>>().ToList();

        Assert.Contains(calculators, c => c is ReceivablesKpiCalculator);
        Assert.NotNull(aggregator);
        Assert.IsType<ReceivableKpiQueryBuilder>(queryBuilder);
        Assert.Equal(3, filters.Count);
    }

    [Fact]
    public async Task Transient_calculators_resolved_within_same_scope_do_not_share_mutable_filter_instances()
    {
        var holding = ReceivablesFactory.CreateCustomer("M-1", manager: "MGR-A");
        var services = BuildConfiguredServices([ReceivablesFactory.CreateReceivable(holding, -120m)]);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();
        var firstCalculator = scope.ServiceProvider.GetServices<ICalculator>().OfType<ReceivablesKpiCalculator>().Single();
        var secondCalculator = scope.ServiceProvider.GetServices<ICalculator>().OfType<ReceivablesKpiCalculator>().Single();
        var firstQueryBuilder = scope.ServiceProvider.GetRequiredService<IKpiQueryBuilder<ReceivableDto>>();
        var secondQueryBuilder = scope.ServiceProvider.GetRequiredService<IKpiQueryBuilder<ReceivableDto>>();
        firstQueryBuilder.InitializeFilters([new KpiFilterDto("MGR-A", Include: false, KpiFilterType.CustomerResponsible)]);

        var secondResult = await secondQueryBuilder
            .SetPeriod(new DateTime(2026, 3, 1), new DateTime(2026, 3, 31))
            .BuildAsync();

        Assert.NotSame(firstCalculator, secondCalculator);
        Assert.Single(secondResult.Transactions);
        Assert.Equal(-120m, secondResult.Transactions.Single().Amount);
    }

    private static ServiceCollection BuildConfiguredServices(IEnumerable<ReceivableDto> receivables)
    {
        var services = new ServiceCollection();
        services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddKpiCalculator();
        services.AddReceivablesKpiCalculator();
        services.RemoveAll<ITransactionDataProvider<CustomerTransactionDto>>();
        services.Replace(ServiceDescriptor.Scoped<ITransactionDataProvider<ReceivableDto>>(
            _ => new StubReceivablesDataProvider(receivables)));
        return services;
    }
}
