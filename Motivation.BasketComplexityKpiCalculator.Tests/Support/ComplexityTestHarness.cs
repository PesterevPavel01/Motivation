using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.BasketComplexityKpiCalculator.Filters;
using Motivation.BasketComplexityKpiCalculator.Mappers;
using Motivation.BasketComplexityKpiCalculator.Models;
using Motivation.BasketComplexityKpiCalculator.Strategies;
using Motivation.Contracts.Dto;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Filters;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.KpiCalculator.Core.Services;
using Motivation.KpiCalculator.Core.Strategies.ResultCalculation;
using Motivation.KpiComplexityCalculator;
using Motivation.KpiComplexityCalculator.Models;

namespace Motivation.BasketComplexityKpiCalculator.Tests.Support;

public static class ComplexityTestHarness
{
    public const string GroupOneCode = "GRP-1";
    public const string GroupTwoCode = "GRP-2";
    public const string GroupThreeCode = "GRP-3";
    public const string SheetGroupCode = "GRP-13";
    public const string OutsideGroupCode = "GRP-OTHER";

    public static ComplexitySettings CreateDefaultSettings(
        List<CorrectionCoefficient>? coefficients = null,
        List<int>? excludedNumberParams = null,
        List<ComplexityGroup>? extraGroups = null)
    {
        var groups = new List<ComplexityGroup>
        {
            new(1, GroupOneCode, "Hardware"),
            new(2, GroupTwoCode, "Fasteners"),
            new(13, SheetGroupCode, "SheetMaterial")
        };

        if (extraGroups is not null)
            groups.AddRange(extraGroups);

        return new ComplexitySettings
        {
            MinUniqueGroups = 16,
            MinRatio = 0.245m,
            IncludeZeroAmountProducts = true,
            AmountExcludedFromNumberParam = 13,
            Groups = groups,
            CorrectionCoefficients = coefficients ?? [],
            ExcludedNumberParams = excludedNumberParams ?? []
        };
    }

    public static ComplexityKpiCalculator CreateCalculator(
        IEnumerable<CustomerTransactionDto> transactions,
        ComplexitySettings? settings = null)
    {
        var hierarchyService = new HierarchyService();
        var dataProvider = new StubTransactionDataProvider(transactions);
        var sharedFilters = new IFilter<CustomerTransactionDto>[]
        {
            new CustomerTransactionsCompanyFilter()
        };
        var queryBuilder = new ComplexityKpiQueryBuilder(
            dataProvider,
            sharedFilters,
            new ComplexityMasterCustomerManagerFilter(),
            new ComplexityMasterCustomerFilter(hierarchyService));
        var configurations = new ComplexityCalculationConfigurations(
            Options.Create(settings ?? CreateDefaultSettings()),
            hierarchyService);
        var strategy = new ComplexityCalculationStrategy(
            new ComplexityItemsMapper(NullLogger<ComplexityItemsMapper>.Instance),
            new ComplexityCalculateProcessor(NullLogger<ComplexityCalculateProcessor>.Instance),
            NullLogger<ComplexityCalculationStrategy>.Instance,
            configurations);

        return new ComplexityKpiCalculator(
            queryBuilder,
            [strategy],
            NullLogger<ComplexityKpiCalculator>.Instance,
            [new StandardKpiResultStrategy()]);
    }

    public static KpiCalculationTask CreateTask(params KpiFilterDto[] filters)
    {
        return new KpiCalculationTask
        {
            PeriodFrom = new DateTime(2026, 1, 1),
            PeriodTo = new DateTime(2026, 1, 31),
            PositionKpiId = Guid.NewGuid(),
            EmployeeId = Guid.NewGuid(),
            CalculationType = nameof(CalculationType.Standard),
            MeasurementUnit = new MeasurementUnitDto("PCS", "Pieces"),
            KpiType = nameof(KpiType.Complexity),
            Weight = 1m,
            MotivationPart = 1000m,
            Target = 10m,
            KpiFilters = filters
        };
    }
}
