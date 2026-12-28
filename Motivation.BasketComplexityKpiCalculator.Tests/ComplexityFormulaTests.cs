using Motivation.BasketComplexityKpiCalculator.Models;
using Motivation.BasketComplexityKpiCalculator.Tests.Support;

namespace Motivation.BasketComplexityKpiCalculator.Tests;

public sealed class ComplexityFormulaTests
{
    [Fact]
    public async Task Holding_meeting_all_groups_and_ratio_threshold_is_counted_as_complex()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateComplexSale("TX-1", customer, 150m, 100m, 750m);
        var calculator = ComplexityTestHarness.CreateCalculator([sale]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Holding_below_ratio_threshold_is_not_counted_as_complex()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateComplexSale("TX-1", customer, 144m, 100m, 756m);
        var calculator = ComplexityTestHarness.CreateCalculator([sale]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Sheet_material_group_amount_is_excluded_from_numerator()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateComplexSale("TX-1", customer, 100m, 100m, 800m);
        var calculator = ComplexityTestHarness.CreateCalculator([sale]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Correction_coefficient_divides_product_amount_in_denominator()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateComplexSale("TX-1", customer, 150m, 100m, 1500m);
        var settings = ComplexityTestHarness.CreateDefaultSettings(
            coefficients: [new CorrectionCoefficient(ComplexityTestHarness.SheetGroupCode, 2m)]);
        var calculator = ComplexityTestHarness.CreateCalculator([sale], settings);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Products_outside_complexity_groups_still_contribute_to_holding_denominator()
    {
        var customer = TransactionFactory.CreateCustomer("CUST-1");
        var sale = TransactionFactory.CreateTransaction(
            "TX-1",
            customer,
            "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 150m),
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 100m),
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 250m),
            TransactionFactory.CreateLine("P-OUT", ComplexityTestHarness.OutsideGroupCode, 1000m));
        var calculator = ComplexityTestHarness.CreateCalculator([sale]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Empty_transaction_set_yields_zero_complex_holdings()
    {
        var calculator = ComplexityTestHarness.CreateCalculator([]);
        var task = ComplexityTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }
}
