using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Motivation.AnalyticsCore.Application.Mappers;
using Motivation.AnalyticsCore.Application.Services.Helpers;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.AnalyticsCore.Domain.Entities;

namespace Motivation.AnalyticsCore.Application.Services;

public class CustomerTransactionService : IEntityServices<CustomerTransactionDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerTransactionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Operation<bool, string>> CreateOrEditAsync(
        Dictionary<string, CustomerTransactionDto> models,
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken)
    {
        var transactionCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.Code));
        if (!transactionCodesResult.Ok)
            return Operation.Error(transactionCodesResult.Error);

        var transactionCodes = transactionCodesResult.Result;
        var saveTransactionCodes = transactionCodes
            .Select(x => x.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existingCustomerTransaction = (await _unitOfWork
            .GetRepository<CustomerTransaction>()
            .GetAllAsync(
                predicate: x =>
                    (x.AsOfDate >= dateStart && x.AsOfDate <= dateEnd)
                    || transactionCodes.Contains(x.Code),
                include: query => query
                    .Include(x => x.CustomerTransactionProducts)
                        .ThenInclude(x => x.Product)
                    .Include(x => x.Company)
                    .Include(x => x.Customer),
                trackingType: TrackingType.Tracking))
            .ToDictionary(
                x => x.Code.Value,
                x => x,
                StringComparer.OrdinalIgnoreCase);

        var deleteMissingEntities = DeleteAllExceptAsync(existingCustomerTransaction, saveTransactionCodes);
        if (!deleteMissingEntities.Ok)
            return Operation.Error(deleteMissingEntities.Error);

        var customerCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.Customer.Code));
        if (!customerCodesResult.Ok)
            return Operation.Error(customerCodesResult.Error);

        var companyCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.Company.Code));
        if (!companyCodesResult.Ok)
            return Operation.Error(companyCodesResult.Error);

        var productCodesResult = CodeValueHelper.CreateDistinct(
            models.Values.SelectMany(x => x.TransactionProducts).Select(x => x.Product.Code));
        if (!productCodesResult.Ok)
            return Operation.Error(productCodesResult.Error);

        var customerCodes = customerCodesResult.Result;
        var companyCodes = companyCodesResult.Result;
        var productCodes = productCodesResult.Result;

        var customers = (await _unitOfWork
            .GetRepository<Customer>()
            .GetAllAsync(
                predicate: x => customerCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(x => x.Code.Value, x => x, StringComparer.OrdinalIgnoreCase);

        var companies = (await _unitOfWork
            .GetRepository<Company>()
            .GetAllAsync(
                predicate: x => companyCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(x => x.Code.Value, x => x, StringComparer.OrdinalIgnoreCase);

        var products = (await _unitOfWork
            .GetRepository<Product>()
            .GetAllAsync(
                predicate: x => productCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(x => x.Code.Value, x => x, StringComparer.OrdinalIgnoreCase);

        var edit = Edit(existingCustomerTransaction, models, companies, customers, products);
        if (!edit.Ok)
            return Operation.Error(edit.Error);

        var create = Create(existingCustomerTransaction, models, companies, customers, products);
        if (!create.Ok)
            return Operation.Error(create.Error);

        return true;
    }

    private Operation<bool, string> Create(
        Dictionary<string, CustomerTransaction> existingEntities,
        Dictionary<string, CustomerTransactionDto> models,
        Dictionary<string, Company> companies,
        Dictionary<string, Customer> customers,
        Dictionary<string, Product> products)
    {
        List<CustomerTransaction> customerTransactions = [];
        foreach (var model in models.Values)
        {
            if (existingEntities.ContainsKey(model.Code))
                continue;

            if (!companies.TryGetValue(model.Company.Code, out var company) || company is null)
                return Operation.Error("Company not found!");

            if (!customers.TryGetValue(model.Customer.Code, out var customer) || customer is null)
                return Operation.Error("Customer not found!");

            var customerTransaction = CustomerTransactionMapper.ToEntity(model, company, customer, products);
            if (!customerTransaction.Ok)
                return Operation.Error(customerTransaction.Error);

            customerTransactions.Add(customerTransaction.Result);
        }

        if (customerTransactions.Count > 0)
        {
            _unitOfWork.GetRepository<CustomerTransaction>().Insert(customerTransactions);
        }

        return true;
    }

    public async Task<Operation<bool, string>> DeleteAsync(DateTime dateStart, DateTime dateEnd)
    {
        var customerTransactions = await _unitOfWork
            .GetRepository<CustomerTransaction>()
            .GetAllAsync(
                predicate: x => x.AsOfDate >= dateStart && x.AsOfDate <= dateEnd,
                trackingType: TrackingType.Tracking);

        _unitOfWork.GetRepository<CustomerTransaction>().Delete(customerTransactions);

        return true;
    }

    private Operation<bool, string> Edit(
        Dictionary<string, CustomerTransaction> existingEntities,
        Dictionary<string, CustomerTransactionDto> models,
        Dictionary<string, Company> companies,
        Dictionary<string, Customer> customers,
        Dictionary<string, Product> products)
    {
        foreach (var (code, entity) in existingEntities)
        {
            if (!models.TryGetValue(code, out var model) || model is null)
                continue;

            if (!companies.TryGetValue(model.Company.Code, out var company) || company is null)
                return Operation.Error("Company not found!");

            if (!customers.TryGetValue(model.Customer.Code, out var customer) || customer is null)
                return Operation.Error("Customer not found!");

            if (!CustomerTransactionChangeDetector.HasChanges(entity, model, company, customer))
                continue;

            var editResult = entity.EditEntity(model, company, customer, products);
            if (!editResult.Ok)
                return Operation.Error(editResult.Error);
        }

        return true;
    }

    private Operation<bool, string> DeleteAllExceptAsync(
        Dictionary<string, CustomerTransaction> existingEntities,
        HashSet<string> saveCodes)
    {
        var deleteCustomerTransactions = existingEntities.Values
            .Where(x => !saveCodes.Contains(x.Code.Value))
            .ToList();

        if (deleteCustomerTransactions.Count > 0)
        {
            _unitOfWork.GetRepository<CustomerTransaction>().Delete(deleteCustomerTransactions);
        }

        return true;
    }
}