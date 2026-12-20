using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Motivation.AnalyticsCore.Application.Mappers;
using Motivation.AnalyticsCore.Application.Services.Helpers;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.AnalyticsCore.Domain.Entities;
using Motivation.AnalyticsCore.Domain.ValueObjects;

namespace Motivation.AnalyticsCore.Application.Services;

public class ReceivableService : IEntityServices<ReceivableDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPeriodEntityCleaner _periodEntityCleaner;

    public ReceivableService(IUnitOfWork unitOfWork, IPeriodEntityCleaner periodEntityCleaner)
    {
        _unitOfWork = unitOfWork;
        _periodEntityCleaner = periodEntityCleaner;
    }

    public async Task<Operation<bool, string>> CreateOrEditAsync(
        Dictionary<string, ReceivableDto> models,
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken)
    {
        var customerCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.Customer.Code));
        if (!customerCodesResult.Ok)
            return Operation.Error(customerCodesResult.Error);

        var companyCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.Company.Code));
        if (!companyCodesResult.Ok)
            return Operation.Error(companyCodesResult.Error);

        var customerCodes = customerCodesResult.Result;
        var companyCodes = companyCodesResult.Result;

        var customers = (await _unitOfWork
            .GetRepository<Customer>()
            .GetAllAsync(
                predicate: x => customerCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(
                x => x.Code.Value.Trim(),
                x => x,
                StringComparer.OrdinalIgnoreCase);

        var companies = (await _unitOfWork
            .GetRepository<Company>()
            .GetAllAsync(
                predicate: x => companyCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(
                x => x.Code.Value,
                x => x,
                StringComparer.OrdinalIgnoreCase);

        List<Receivable> receivables = new(models.Count);

        foreach (var model in models.Values)
        {
            if (!companies.TryGetValue(model.Company.Code, out var company))
                return Operation.Error("Company not found!");
            if (company is null)
                return Operation.Error("Company is null!");

            if (!customers.TryGetValue(model.Customer.Code, out var customer))
                return Operation.Error("Customer not found!");
            if (customer is null)
                return Operation.Error("Customer is null!");

            var receivable = ReceivableMapper.ToEntity(model, company, customer);
            if (!receivable.Ok)
                return Operation.Error(receivable.Error);
            receivables.Add(receivable.Result);
        }

        if (receivables.Count > 0)
        {
            _unitOfWork.GetRepository<Receivable>().Insert(receivables);
        }

        return true;
    }

    public async Task<Operation<bool, string>> DeleteAsync(DateTime dateStart, DateTime dateEnd)
    {
        await _periodEntityCleaner.DeleteReceivablesAsync(dateStart, dateEnd);
        return true;
    }
}