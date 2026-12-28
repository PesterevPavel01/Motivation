using Motivation.AnalyticsCore.Contracts.Models;

namespace Motivation.BasketComplexityKpiCalculator.Tests.Support;

public static class TransactionFactory
{
    private static readonly CompanyDto DefaultCompany = new()
    {
        Code = "COMP-1",
        Title = "Main Company"
    };

    public static CustomerDto CreateCustomer(
        string code,
        string? manager = null,
        CustomerDto? master = null,
        CustomerGroupDto? group = null)
    {
        return new CustomerDto
        {
            Code = code,
            Title = code,
            Manager = manager,
            MasterCustomer = master,
            CustomerGroup = group
        };
    }

    public static CustomerGroupDto CreateCustomerGroup(string code, CustomerGroupDto? parent = null)
    {
        return new CustomerGroupDto
        {
            Code = code,
            Title = code,
            ParentGroup = parent
        };
    }

    public static ProductDto CreateProduct(string code, string groupCode)
    {
        return new ProductDto
        {
            Code = code,
            Title = code,
            ProductGroup = new ProductGroupDto
            {
                Code = groupCode,
                Title = groupCode
            }
        };
    }

    public static TransactionProductDto CreateLine(
        string productCode,
        string groupCode,
        decimal amount,
        decimal quantity = 1m)
    {
        return new TransactionProductDto
        {
            Product = CreateProduct(productCode, groupCode),
            Amount = amount,
            Quantity = quantity
        };
    }

    public static CustomerTransactionDto CreateTransaction(
        string code,
        CustomerDto customer,
        string type,
        params TransactionProductDto[] lines)
    {
        return new CustomerTransactionDto
        {
            Code = code,
            Customer = customer,
            AsOfDate = new DateTime(2026, 1, 15),
            Responsible = "RESP-1",
            Type = type,
            Amount = lines.Sum(x => x.Amount),
            TransactionProducts = [.. lines],
            Company = DefaultCompany
        };
    }

    public static CustomerTransactionDto CreateComplexSale(
        string code,
        CustomerDto customer,
        decimal groupOneAmount = 150m,
        decimal groupTwoAmount = 100m,
        decimal sheetGroupAmount = 750m)
    {
        return CreateTransaction(
            code,
            customer,
            "Sale",
            CreateLine($"{code}-P1", ComplexityTestHarness.GroupOneCode, groupOneAmount),
            CreateLine($"{code}-P2", ComplexityTestHarness.GroupTwoCode, groupTwoAmount),
            CreateLine($"{code}-P13", ComplexityTestHarness.SheetGroupCode, sheetGroupAmount));
    }
}
