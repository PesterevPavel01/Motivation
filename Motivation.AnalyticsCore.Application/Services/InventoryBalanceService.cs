using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Motivation.AnalyticsCore.Application.Services.Helpers;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.AnalyticsCore.Domain.Entities;
using Motivation.AnalyticsCore.Mappers;

namespace Motivation.AnalyticsCore.Application.Services;

public sealed class InventoryBalanceService : IEntityServices<InventoryBalanceDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPeriodEntityCleaner _periodEntityCleaner;

    public InventoryBalanceService(IUnitOfWork unitOfWork, IPeriodEntityCleaner periodEntityCleaner)
    {
        _unitOfWork = unitOfWork;
        _periodEntityCleaner = periodEntityCleaner;
    }

    public async Task<Operation<bool, string>> CreateOrEditAsync(
        Dictionary<string, InventoryBalanceDto> models,
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken)
    {
        var productCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.ProductCode));
        if (!productCodesResult.Ok)
            return Operation.Error(productCodesResult.Error);

        var warehouseCodesResult = CodeValueHelper.CreateDistinct(models.Values.Select(x => x.WarehouseCode));
        if (!warehouseCodesResult.Ok)
            return Operation.Error(warehouseCodesResult.Error);

        var productCodes = productCodesResult.Result;
        var warehouseCodes = warehouseCodesResult.Result;

        var products = (await _unitOfWork
            .GetRepository<Product>()
            .GetAllAsync(
                predicate: x => productCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(
                x => x.Code.Value,
                x => x,
                StringComparer.OrdinalIgnoreCase);

        var warehouses = (await _unitOfWork
            .GetRepository<Warehouse>()
            .GetAllAsync(
                predicate: x => warehouseCodes.Contains(x.Code),
                trackingType: TrackingType.Tracking))
            .ToDictionary(
                x => x.Code.Value,
                x => x,
                StringComparer.OrdinalIgnoreCase);

        var create = Create(models, products, warehouses);
        if (!create.Ok)
            return Operation.Error(create.Error);

        return true;
    }

    public async Task<Operation<bool, string>> DeleteAsync(DateTime dateStart, DateTime dateEnd)
    {
        await _periodEntityCleaner.DeleteInventoryBalancesAsync(dateStart, dateEnd);
        return true;
    }

    private Operation<bool, string> Create(
        Dictionary<string, InventoryBalanceDto> models,
        Dictionary<string, Product> products,
        Dictionary<string, Warehouse> warehouses)
    {
        List<InventoryBalance> inventoryBalances = new(models.Count);
        foreach (var model in models.Values)
        {
            if (!products.TryGetValue(model.ProductCode, out var product) || product is null)
                return Operation.Error("Product not found!");

            if (!warehouses.TryGetValue(model.WarehouseCode, out var warehouse) || warehouse is null)
                return Operation.Error("Warehouse not found!");

            var inventoryBalance = InventoryBalanceMapper.ToEntity(model, product, warehouse);
            if (!inventoryBalance.Ok)
                return Operation.Error(inventoryBalance.Error);

            inventoryBalances.Add(inventoryBalance.Result);
        }

        if (inventoryBalances.Count > 0)
        {
            _unitOfWork.GetRepository<InventoryBalance>().Insert(inventoryBalances);
        }

        return true;
    }
}