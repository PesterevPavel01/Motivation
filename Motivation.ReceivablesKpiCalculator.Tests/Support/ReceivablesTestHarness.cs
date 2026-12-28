using Microsoft.Extensions.Logging.Abstractions;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;
using Motivation.KpiCalculator.Core.Services;
using Motivation.KpiCalculator.Core.Strategies.ResultCalculation;
using Motivation.ReceivablesKpiCalculator.Filters;
using Motivation.ReceivablesKpiCalculator.Services;
using Motivation.ReceivablesKpiCalculator.Strategies;

namespace Motivation.ReceivablesKpiCalculator.Tests.Support;

public static class ReceivablesTestHarness
{
    public static ReceivablesKpiCalculator CreateCalculator(IEnumerable<ReceivableDto> receivables)
    {
        var hierarchyService = new HierarchyService();
        IFilter<ReceivableDto>[] filters =
        [
            new ReceivablesCompanyFilter(),
            new ReceivablesCustomerFilter(hierarchyService),
            new ReceivablesCustomerManagerFilter()
        ];

        var queryBuilder = new ReceivableKpiQueryBuilder(
            new StubReceivablesDataProvider(receivables),
            new ReceivablesBalanceAggregator(),
            filters);

        return new ReceivablesKpiCalculator(
            queryBuilder,
            [new AmountReceivableCalculationStrategy()],
            NullLogger<ReceivablesKpiCalculator>.Instance,
            [new StandardKpiResultStrategy()]);
    }

    public static KpiCalculationTask CreateTask(params KpiFilterDto[] filters) =>
        new()
        {
            PeriodFrom = new DateTime(2026, 3, 1),
            PeriodTo = new DateTime(2026, 3, 31),
            PositionKpiId = Guid.NewGuid(),
            EmployeeId = Guid.NewGuid(),
            CalculationType = nameof(CalculationType.Standard),
            MeasurementUnit = new MeasurementUnitDto("RUB", "RUB"),
            KpiType = nameof(KpiType.Receivables),
            Target = 100m,
            Weight = 100m,
            MotivationPart = 100m,
            KpiFilters = filters
        };
}
