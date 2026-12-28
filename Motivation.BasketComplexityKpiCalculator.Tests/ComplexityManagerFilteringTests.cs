using Motivation.BasketComplexityKpiCalculator.Tests.Support;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;

namespace Motivation.BasketComplexityKpiCalculator.Tests;

public sealed class ComplexityManagerFilteringTests
{
    [Fact]
    public async Task Manager_filter_includes_child_transactions_whose_master_matches_manager()
    {
        var master = TransactionFactory.CreateCustomer("MASTER-1", manager: "MGR-A");
        var childOther = TransactionFactory.CreateCustomer("CHILD-1", manager: "MGR-B", master: master);
        var childNoMgr = TransactionFactory.CreateCustomer("CHILD-2", manager: null, master: master);
        var tx1 = TransactionFactory.CreateTransaction(
            "TX-1", childOther, "Sale",
            TransactionFactory.CreateLine("P1", ComplexityTestHarness.GroupOneCode, 150m),
            TransactionFactory.CreateLine("P2", ComplexityTestHarness.GroupTwoCode, 100m));
        var tx2 = TransactionFactory.CreateTransaction(
            "TX-2", childNoMgr, "Sale",
            TransactionFactory.CreateLine("P13", ComplexityTestHarness.SheetGroupCode, 750m));
        var calculator = ComplexityTestHarness.CreateCalculator([tx1, tx2]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Manager_filter_excludes_child_transactions_whose_master_belongs_to_another_manager()
    {
        var otherMaster = TransactionFactory.CreateCustomer("MASTER-2", manager: "MGR-B");
        var foreignChild = TransactionFactory.CreateCustomer("CHILD-3", manager: "MGR-A", master: otherMaster);
        var calculator = ComplexityTestHarness.CreateCalculator(
            [TransactionFactory.CreateComplexSale("TX-3", foreignChild)]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(0m, result.Result.Value);
    }

    [Fact]
    public async Task Self_sufficient_customer_without_master_acts_as_own_holding()
    {
        var standalone = TransactionFactory.CreateCustomer("SOLO-1", manager: "MGR-A", master: null);
        var other = TransactionFactory.CreateCustomer("SOLO-2", manager: "MGR-B", master: null);
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-1", standalone),
            TransactionFactory.CreateComplexSale("TX-2", other)
        ]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Customer_with_blank_master_code_falls_back_to_self_as_holding()
    {
        var blankMaster = TransactionFactory.CreateCustomer("   ", manager: "MGR-OTHER");
        var customer = TransactionFactory.CreateCustomer("CUST-1", manager: "MGR-A", master: blankMaster);
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-1", customer)
        ]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(1m, result.Result.Value);
    }

    [Fact]
    public async Task Multiple_managers_filter_sums_complex_holdings_across_selected_managers()
    {
        var masterB2 = TransactionFactory.CreateCustomer("MASTER-B2", manager: "MGR-B");
        var childB2 = TransactionFactory.CreateCustomer("CHILD-B2", manager: "MGR-OTHER", master: masterB2);
        var calculator = ComplexityTestHarness.CreateCalculator(
        [
            TransactionFactory.CreateComplexSale("TX-A", TransactionFactory.CreateCustomer("MASTER-A", manager: "MGR-A")),
            TransactionFactory.CreateComplexSale("TX-B1", TransactionFactory.CreateCustomer("MASTER-B1", manager: "MGR-B")),
            TransactionFactory.CreateComplexSale("TX-B2", childB2),
            TransactionFactory.CreateComplexSale("TX-C", TransactionFactory.CreateCustomer("MASTER-C", manager: "MGR-C"))
        ]);
        var task = ComplexityTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible),
            new KpiFilterDto("MGR-B", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(3m, result.Result.Value);
    }
}
