using Motivation.BasketComplexityKpiCalculator.Tests.Support;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;

namespace Motivation.BasketComplexityKpiCalculator.Tests;

public sealed class ComplexityCustomerFilteringTests
{
    [Fact]
    public async Task Calculation_without_manager_filter_includes_unassigned_holdings_and_honors_customer_exclusions()
    {
        var unassigned = TransactionFactory.CreateCustomer("UNASSIGNED", manager: null);
        var excluded = TransactionFactory.CreateCustomer("EXCLUDED", manager: "MGR-A");
        var included = TransactionFactory.CreateCustomer("INCLUDED", manager: "MGR-B");
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-1", unassigned),
            TransactionFactory.CreateComplexSale("TX-2", excluded),
            TransactionFactory.CreateComplexSale("TX-3", included)
        ]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("EXCLUDED", Include: false, KpiFilterType.Customer));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(2m, result.Result.Value);
    }

    [Fact]
    public async Task Excluding_master_customer_excludes_entire_holding()
    {
        var excludedMaster = TransactionFactory.CreateCustomer("MASTER-EXCL", manager: "MGR-A");
        var childOfExcluded = TransactionFactory.CreateCustomer("CHILD-1", manager: "MGR-A", master: excludedMaster);
        var activeHolding = TransactionFactory.CreateCustomer("MASTER-OK", manager: "MGR-A");
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-1", childOfExcluded),
            TransactionFactory.CreateComplexSale("TX-2", activeHolding)
        ]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MASTER-EXCL", Include: false, KpiFilterType.Customer));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Excluding_master_customer_group_excludes_entire_holding()
    {
        var parentGroup = TransactionFactory.CreateCustomerGroup("GRP-PARENT");
        var childGroup = TransactionFactory.CreateCustomerGroup("GRP-CHILD", parent: parentGroup);
        var excludedMaster = TransactionFactory.CreateCustomer("MASTER-EXCL", manager: "MGR-A", group: childGroup);
        var childOfExcluded = TransactionFactory.CreateCustomer("CHILD-1", manager: "MGR-A", master: excludedMaster);
        var activeHolding = TransactionFactory.CreateCustomer("MASTER-OK", manager: "MGR-A");
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-1", childOfExcluded),
            TransactionFactory.CreateComplexSale("TX-2", activeHolding)
        ]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("GRP-PARENT", Include: false, KpiFilterType.Customer));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Sequential_calculations_with_different_filters_do_not_leak_filter_state()
    {
        var holdingA = TransactionFactory.CreateCustomer("MASTER-A", manager: "MGR-A");
        var holdingB = TransactionFactory.CreateCustomer("MASTER-B", manager: "MGR-B");
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-A", holdingA),
            TransactionFactory.CreateComplexSale("TX-B", holdingB)
        ]);
        await calculator.CalculateKpiAsync(ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible),
            new KpiFilterDto("MASTER-B", Include: false, KpiFilterType.Customer)));
        var unfilteredTask = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(unfilteredTask);

        Assert.True(result.Ok);
        Assert.Equal(2m, result.Result.Value);
    }
}
