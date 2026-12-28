using Motivation.BasketComplexityKpiCalculator.Tests.Support;
using Motivation.KpiComplexityCalculator.Models;

namespace Motivation.BasketComplexityKpiCalculator.Tests;

public sealed class ComplexityReturnAndExclusionFormulaTests
{
    [Fact]
    public async Task Zero_amount_sale_counts_group_presence_without_inflating_denominator()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 244m),
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 0m),
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 756m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Excluded_number_param_is_omitted_from_group_sum()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var settings = ComplexityTestHarness.CreateDefaultSettings(
            excludedNumberParams: [3],
            extraGroups: [new ComplexityGroup(3, ComplexityTestHarness.GroupThreeCode, "Excluded")]);
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 150m),
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 150m),
            TransactionFactory.CreateLine("P3", ComplexityTestHarness.GroupThreeCode, 200m),
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 500m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale], settings);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Excluded_number_param_is_omitted_from_numerator()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var settings = ComplexityTestHarness.CreateDefaultSettings(
            excludedNumberParams: [3],
            extraGroups: [new ComplexityGroup(3, ComplexityTestHarness.GroupThreeCode, "Excluded")]);
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 100m),
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 100m),
            TransactionFactory.CreateLine("P3", ComplexityTestHarness.GroupThreeCode, 200m),
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 600m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale], settings);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Holding_missing_required_complexity_group_is_not_counted_as_complex()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 500m),
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 500m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }
}
