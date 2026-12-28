using Motivation.BasketComplexityKpiCalculator.Tests.Support;

namespace Motivation.BasketComplexityKpiCalculator.Tests;

public sealed class ComplexityReturnFormulaTests
{
    [Fact]
    public async Task Zero_amount_return_does_not_count_as_positive_group_sale()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 250m),
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 750m));
        var zeroReturn = TransactionFactory.CreateTransaction(
            "TX-2",
            customer,
            "Return",
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 0m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale, zeroReturn]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Return_reduces_numerator_and_drops_holding_below_ratio_threshold()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateComplexSale("TX-1", customer, 300m, 100m, 1000m);
        var returnTx = TransactionFactory.CreateTransaction(
            "TX-2",
            customer,
            "Return",
            TransactionFactory.CreateLine("TX-1-P1", ComplexityTestHarness.GroupOneCode, -100m, -1m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale, returnTx]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Return_on_sheet_material_reduces_denominator_and_raises_ratio_above_threshold()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateComplexSale("TX-1", customer, 150m, 95m, 855m);
        var returnTx = TransactionFactory.CreateTransaction(
            "TX-2",
            customer,
            "Return",
            TransactionFactory.CreateLine("TX-1-P13", ComplexityTestHarness.SheetGroupCode, -100m, -1m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale, returnTx]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Group_with_only_return_and_no_positive_sale_does_not_count_group_presence()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 350m),
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 650m));
        var returnTx = TransactionFactory.CreateTransaction(
            "TX-2",
            customer,
            "Return",
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, -50m, -1m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale, returnTx]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }
}
