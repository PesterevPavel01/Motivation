using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.ReceivablesKpiCalculator.Tests.Support;

namespace Motivation.ReceivablesKpiCalculator.Tests;

public sealed class ReceivablesAggregationAndCompanyTests
{
    [Fact]
    public async Task Unfiltered_calculation_sums_negative_holding_balances_and_ignores_credit_overpayments()
    {
        var holdingA = ReceivablesFactory.CreateCustomer("M-A");
        var holdingB = ReceivablesFactory.CreateCustomer("M-B");
        var holdingC = ReceivablesFactory.CreateCustomer("M-C");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-A1", master: holdingA), -100m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-A2", master: holdingA), -50m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-B1", master: holdingB), 80m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-C1", master: holdingC), 25m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-C2", master: holdingC), -25m)
        ]);
        var task = ReceivablesTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(150m, result.Result.Value);
    }

    [Fact]
    public async Task Holding_balance_nets_debt_and_overpayment_across_all_selected_companies()
    {
        var holding = ReceivablesFactory.CreateCustomer("M-1");
        var companyA = ReceivablesFactory.CreateCompany("CMP-A");
        var companyB = ReceivablesFactory.CreateCompany("CMP-B");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-1", master: holding), -100m, companyA),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-2", master: holding), 60m, companyB)
        ]);
        var task = ReceivablesTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(40m, result.Result.Value);
    }

    [Fact]
    public async Task Company_inclusion_filter_excludes_other_organizations_before_holding_netting()
    {
        var holding = ReceivablesFactory.CreateCustomer("M-1");
        var companyA = ReceivablesFactory.CreateCompany("CMP-A");
        var companyB = ReceivablesFactory.CreateCompany("CMP-B");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-1", master: holding), -100m, companyA),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-2", master: holding), 60m, companyB)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("CMP-A", Include: true, KpiFilterType.Company));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(100m, result.Result.Value);
    }

    [Fact]
    public async Task Company_exclusion_filter_removes_excluded_organization_before_holding_netting()
    {
        var holding = ReceivablesFactory.CreateCustomer("M-1");
        var companyA = ReceivablesFactory.CreateCompany("CMP-A");
        var companyB = ReceivablesFactory.CreateCompany("CMP-B");
        var companyC = ReceivablesFactory.CreateCompany("CMP-C");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-1", master: holding), -100m, companyA),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-2", master: holding), -50m, companyB),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-3", master: holding), 40m, companyC)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("CMP-C", Include: false, KpiFilterType.Company));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(150m, result.Result.Value);
    }

    [Fact]
    public async Task Calculation_without_net_debtors_produces_unsigned_zero()
    {
        var holdingA = ReceivablesFactory.CreateCustomer("M-A");
        var holdingB = ReceivablesFactory.CreateCustomer("M-B");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(holdingA, 50m),
            ReceivablesFactory.CreateReceivable(holdingB, 0m)
        ]);
        var task = ReceivablesTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
        Assert.False(decimal.IsNegative(result.Result.Value));
        Assert.Equal("0", result.Result.Value.ToString());
    }
}
