using Motivation.AnalyticsCore.Contracts.Models;

namespace Motivation.ReceivablesKpiCalculator.Tests.Support;

public static class ReceivablesFactory
{
    public static readonly DateTime DefaultDate = new(2026, 3, 15);

    public static CompanyDto CreateCompany(string code, string? title = null) =>
        new()
        {
            Code = code,
            Title = title ?? code
        };

    public static CustomerGroupDto CreateGroup(string code, CustomerGroupDto? parent = null, string? title = null) =>
        new()
        {
            Code = code,
            Title = title ?? code,
            ParentGroup = parent
        };

    public static CustomerDto CreateCustomer(
        string code,
        string? manager = null,
        CustomerDto? master = null,
        CustomerGroupDto? group = null,
        string? title = null) =>
        new()
        {
            Code = code,
            Title = title ?? code,
            Manager = manager,
            MasterCustomer = master,
            CustomerGroup = group
        };

    public static ReceivableDto CreateReceivable(
        CustomerDto customer,
        decimal amount,
        CompanyDto? company = null,
        DateTime? asOfDate = null) =>
        new()
        {
            Customer = customer,
            Amount = amount,
            Company = company ?? CreateCompany("CMP-A"),
            AsOfDate = asOfDate ?? DefaultDate
        };
}
