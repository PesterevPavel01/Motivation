using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.ReceivablesKpiCalculator.Tests.Support;

namespace Motivation.ReceivablesKpiCalculator.Tests;

public sealed class ReceivablesEffectiveMasterAndCustomerTests
{
    [Fact]
    public async Task Standalone_customer_without_master_acts_as_own_holding()
    {
        var standalone = ReceivablesFactory.CreateCustomer("SOLO-1", manager: "MGR-A", master: null);
        var master = ReceivablesFactory.CreateCustomer("M-2", manager: "MGR-B");
        var child = ReceivablesFactory.CreateCustomer("C-2", manager: "MGR-B", master: master);
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(standalone, -120m),
            ReceivablesFactory.CreateReceivable(child, -80m)
        ]);
        var totalTask = ReceivablesTestHarness.CreateTask();
        var filteredTask = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var totalResult = await calculator.CalculateKpiAsync(totalTask);
        var filteredResult = await calculator.CalculateKpiAsync(filteredTask);

        Assert.True(totalResult.Ok);
        Assert.Equal(200m, totalResult.Result.Value);
        Assert.True(filteredResult.Ok);
        Assert.Equal(120m, filteredResult.Result.Value);
    }

    [Fact]
    public async Task Customer_with_blank_master_code_falls_back_to_self_as_effective_master()
    {
        var blankMaster = ReceivablesFactory.CreateCustomer("   ", manager: "MGR-OTHER");
        var customer = ReceivablesFactory.CreateCustomer("CUST-1", manager: "MGR-A", master: blankMaster);
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(customer, -95m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(95m, result.Result.Value);
    }

    [Fact]
    public async Task Direct_master_balance_nets_with_child_customer_balances_in_same_holding()
    {
        var master = ReceivablesFactory.CreateCustomer("M-1", master: null);
        var child = ReceivablesFactory.CreateCustomer("C-1", master: master);
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(master, 30m),
            ReceivablesFactory.CreateReceivable(child, -100m)
        ]);
        var task = ReceivablesTestHarness.CreateTask();

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(70m, result.Result.Value);
    }

    [Fact]
    public async Task Customer_inclusion_filter_matches_parent_group_of_effective_master_including_standalone_customer()
    {
        var rootGroup = ReceivablesFactory.CreateGroup("GRP-ROOT");
        var subGroup = ReceivablesFactory.CreateGroup("GRP-SUB", parent: rootGroup);
        var otherGroup = ReceivablesFactory.CreateGroup("GRP-OTHER");
        var masterA = ReceivablesFactory.CreateCustomer("M-A", group: subGroup);
        var childA = ReceivablesFactory.CreateCustomer("C-A", master: masterA, group: otherGroup);
        var standaloneB = ReceivablesFactory.CreateCustomer("SOLO-B", master: null, group: subGroup);
        var masterC = ReceivablesFactory.CreateCustomer("M-C", group: otherGroup);
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(childA, -90m),
            ReceivablesFactory.CreateReceivable(standaloneB, -60m),
            ReceivablesFactory.CreateReceivable(masterC, -200m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("GRP-ROOT", Include: true, KpiFilterType.Customer));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(150m, result.Result.Value);
    }

    [Fact]
    public async Task Customer_exclusion_filter_removes_matching_holding_after_balance_aggregation()
    {
        var excludedMaster = ReceivablesFactory.CreateCustomer("M-EXCL");
        var keptMaster = ReceivablesFactory.CreateCustomer("M-KEEP");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-1", master: excludedMaster), -100m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-2", master: excludedMaster), -25m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-3", master: keptMaster), -75m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("M-EXCL", Include: false, KpiFilterType.Customer));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(75m, result.Result.Value);
    }
}
