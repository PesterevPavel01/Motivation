using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Motivation.AnalyticsCore.Application.Mappers;
using Motivation.AnalyticsCore.Application.Services.Helpers;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.AnalyticsCore.Domain.Entities;

namespace Motivation.AnalyticsCore.Application.Services
{
    public sealed class WarehouseTransactionService : IEntityServices<WarehouseTransactionDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public WarehouseTransactionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Operation<bool, string>> CreateOrEditAsync(
            Dictionary<string, WarehouseTransactionDto> models,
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

            var existingWarehouseTransaction = (await _unitOfWork
                .GetRepository<WarehouseTransaction>()
                .GetAllAsync(
                    predicate: x =>
                        (x.AsOfDate >= dateStart && x.AsOfDate <= dateEnd)
                        || transactionCodes.Contains(x.Code),
                    include: query => query
                        .Include(x => x.Product)
                        .Include(x => x.Warehouse),
                    trackingType: TrackingType.Tracking))
                .ToDictionary(x => x.Code.Value, x => x, StringComparer.OrdinalIgnoreCase);

            var deleteMissingEntities = DeleteAllExceptAsync(existingWarehouseTransaction, saveTransactionCodes);
            if (!deleteMissingEntities.Ok)
                return Operation.Error(deleteMissingEntities.Error);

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
                .ToDictionary(x => x.Code.Value, x => x, StringComparer.OrdinalIgnoreCase);

            var warehouses = (await _unitOfWork
                .GetRepository<Warehouse>()
                .GetAllAsync(
                    predicate: x => warehouseCodes.Contains(x.Code),
                    trackingType: TrackingType.Tracking))
                .ToDictionary(x => x.Code.Value, x => x, StringComparer.OrdinalIgnoreCase);

            var edit = Edit(existingWarehouseTransaction, models, products, warehouses);
            if (!edit.Ok)
                return Operation.Error(edit.Error);

            var create = Create(existingWarehouseTransaction, models, products, warehouses);
            if (!create.Ok)
                return Operation.Error(create.Error);

            return true;
        }

        private Operation<bool, string> Create(
            Dictionary<string, WarehouseTransaction> existingEntities,
            Dictionary<string, WarehouseTransactionDto> models,
            Dictionary<string, Product> products,
            Dictionary<string, Warehouse> warehouses)
        {
            List<WarehouseTransaction> warehouseTransactions = [];
            foreach (var model in models.Values)
            {
                if (existingEntities.ContainsKey(model.Code))
                    continue;

                if (!products.TryGetValue(model.ProductCode, out var product) || product is null)
                    return Operation.Error("Product not found!");

                if (!warehouses.TryGetValue(model.WarehouseCode, out var warehouse) || warehouse is null)
                    return Operation.Error("Warehouse not found!");

                var warehouseTransaction = WarehouseTransactionMapper.ToEntity(model, product, warehouse);
                if (!warehouseTransaction.Ok)
                    return Operation.Error(warehouseTransaction.Error);

                warehouseTransactions.Add(warehouseTransaction.Result);
            }

            if (warehouseTransactions.Count > 0)
            {
                _unitOfWork.GetRepository<WarehouseTransaction>().Insert(warehouseTransactions);
            }

            return true;
        }

        private Operation<bool, string> Edit(
            Dictionary<string, WarehouseTransaction> existingEntities,
            Dictionary<string, WarehouseTransactionDto> models,
            Dictionary<string, Product> products,
            Dictionary<string, Warehouse> warehouses)
        {
            foreach (var (code, entity) in existingEntities)
            {
                if (!models.TryGetValue(code, out var model) || model is null)
                    continue;

                if (!products.TryGetValue(model.ProductCode, out var product) || product is null)
                    return Operation.Error("Product not found!");

                if (!warehouses.TryGetValue(model.WarehouseCode, out var warehouse) || warehouse is null)
                    return Operation.Error("Warehouse not found!");

                var editResult = entity.EditEntity(model, warehouse, product);
                if (!editResult.Ok)
                    return Operation.Error(editResult.Error);
            }

            return true;
        }

        private Operation<bool, string> DeleteAllExceptAsync(
            Dictionary<string, WarehouseTransaction> existingEntities,
            HashSet<string> saveCodes)
        {
            var deleteWarehouseTransactions = existingEntities.Values
                .Where(x => !saveCodes.Contains(x.Code.Value))
                .ToList();

            if (deleteWarehouseTransactions.Count > 0)
            {
                _unitOfWork.GetRepository<WarehouseTransaction>().Delete(deleteWarehouseTransactions);
            }

            return true;
        }

        public Task<Operation<bool, string>> DeleteAsync(DateTime dateStart, DateTime dateEnd)
        {
            throw new NotImplementedException();
        }
    }
}