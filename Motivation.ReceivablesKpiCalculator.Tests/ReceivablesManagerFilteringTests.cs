using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.ReceivablesKpiCalculator.Tests.Support;

namespace Motivation.ReceivablesKpiCalculator.Tests;

public sealed class ReceivablesManagerFilteringTests
{
    [Fact]
    public async Task Single_manager_filter_evaluates_effective_master_manager_instead_of_child_manager()
    {
        var masterA = ReceivablesFactory.CreateCustomer("M-1", manager: "MGR-A");
        var masterB = ReceivablesFactory.CreateCustomer("M-2", manager: "MGR-B");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-1", manager: "MGR-B", master: masterA), -100m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-2", manager: null, master: masterA), -40m),
            ReceivablesFactory.CreateReceivable(ReceivablesFactory.CreateCustomer("C-3", manager: "MGR-A", master: masterB), -90m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(140m, result.Result.Value);
    }

    [Fact]
    public async Task Multiple_included_managers_sum_net_debts_across_all_selected_managers()
    {
        var managerADebt = ReceivablesFactory.CreateCustomer("M-A1", manager: "MGR-A");
        var managerAOverpaid = ReceivablesFactory.CreateCustomer("M-A2", manager: "MGR-A");
        var managerBDebt = ReceivablesFactory.CreateCustomer("M-B1", manager: "MGR-B");
        var managerCDebt = ReceivablesFactory.CreateCustomer("M-C1", manager: "MGR-C");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(managerADebt, -100m),
            ReceivablesFactory.CreateReceivable(managerAOverpaid, 50m),
            ReceivablesFactory.CreateReceivable(managerBDebt, -70m),
            ReceivablesFactory.CreateReceivable(managerCDebt, -300m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible),
            new KpiFilterDto("MGR-B", Include: true, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(170m, result.Result.Value);
    }

    [Fact]
    public async Task Manager_exclusion_without_inclusions_removes_excluded_manager_and_keeps_unassigned_holdings()
    {
        var excluded = ReceivablesFactory.CreateCustomer("M-1", manager: "MGR-EXCL");
        var kept = ReceivablesFactory.CreateCustomer("M-2", manager: "MGR-OK");
        var unassigned = ReceivablesFactory.CreateCustomer("M-3", manager: null);
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(excluded, -100m),
            ReceivablesFactory.CreateReceivable(kept, -80m),
            ReceivablesFactory.CreateReceivable(unassigned, -45m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("MGR-EXCL", Include: false, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(125m, result.Result.Value);
    }

    [Fact]
    public async Task Combined_manager_inclusion_and_exclusion_retains_only_included_non_excluded_managers_and_drops_unassigned()
    {
        var managerA = ReceivablesFactory.CreateCustomer("M-1", manager: "MGR-A");
        var managerB = ReceivablesFactory.CreateCustomer("M-2", manager: "MGR-B");
        var unassigned = ReceivablesFactory.CreateCustomer("M-3", manager: null);
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(managerA, -100m),
            ReceivablesFactory.CreateReceivable(managerB, -80m),
            ReceivablesFactory.CreateReceivable(unassigned, -50m)
        ]);
        var task = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible),
            new KpiFilterDto("MGR-B", Include: true, KpiFilterType.CustomerResponsible),
            new KpiFilterDto("MGR-B", Include: false, KpiFilterType.CustomerResponsible));

        var result = await calculator.CalculateKpiAsync(task);

        Assert.True(result.Ok);
        Assert.Equal(100m, result.Result.Value);
    }

    [Fact]
    public async Task Sequential_calculations_with_different_filters_do_not_leak_previous_filter_state()
    {
        var companyA = ReceivablesFactory.CreateCompany("CMP-A");
        var companyB = ReceivablesFactory.CreateCompany("CMP-B");
        var customerA = ReceivablesFactory.CreateCustomer("M-1", manager: "MGR-A");
        var customerB = ReceivablesFactory.CreateCustomer("M-2", manager: "MGR-B");
        var calculator = ReceivablesTestHarness.CreateCalculator(
        [
            ReceivablesFactory.CreateReceivable(customerA, -100m, companyA),
            ReceivablesFactory.CreateReceivable(customerB, -200m, companyB)
        ]);
        var restrictiveTask = ReceivablesTestHarness.CreateTask(
            new KpiFilterDto("CMP-A", Include: true, KpiFilterType.Company),
            new KpiFilterDto("M-1", Include: true, KpiFilterType.Customer),
            new KpiFilterDto("MGR-A", Include: true, KpiFilterType.CustomerResponsible));
        var unfilteredTask = ReceivablesTestHarness.CreateTask();

        var firstResult = await calculator.CalculateKpiAsync(restrictiveTask);
        var secondResult = await calculator.CalculateKpiAsync(unfilteredTask);

        Assert.True(firstResult.Ok);
        Assert.Equal(100m, firstResult.Result.Value);
        Assert.True(secondResult.Ok);
        Assert.Equal(300m, secondResult.Result.Value);
    }
}
