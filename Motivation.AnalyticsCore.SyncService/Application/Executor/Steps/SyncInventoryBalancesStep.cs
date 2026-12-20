using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Motivation.AnaliticsCore.SyncService.Application.Interfaces;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;

namespace Motivation.AnaliticsCore.SyncService.Application.Executor.Steps
{
    public class SyncInventoryBalancesStep : ISyncStep
    {
        private readonly IEntityServices<InventoryBalanceDto> _inventoryBalanceService;
        private readonly IUnitOfWork _unitOfWork;

        public SyncInventoryBalancesStep(IEntityServices<InventoryBalanceDto> inventoryBalanceService, IUnitOfWork unitOfWork)
        {
            _inventoryBalanceService = inventoryBalanceService;
            _unitOfWork = unitOfWork;
        }

        public int OrderIndex => 9;

        public async Task<Operation<bool, string>> ExecuteAsync(SyncDto model, DateTime dateStart, DateTime dateEnd, CancellationToken cancellationToken)
        {
            await using var inventoryTransaction = await _unitOfWork.BeginTransactionAsync();

            var deleteInventoryBalances = await _inventoryBalanceService.DeleteAsync(dateStart, dateEnd);
            if (!deleteInventoryBalances.Ok)
            {
                await inventoryTransaction.RollbackAsync(cancellationToken);
                return Operation.Error(deleteInventoryBalances.Error);
            }

            var balances = new Dictionary<string, InventoryBalanceDto>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in model.InventoryBalances)
            {
                var key = $"{item.ProductCode}|{item.WarehouseCode}|{item.AsOfDate:O}";
                balances[key] = item;
            }

            var inventoryBalances = await _inventoryBalanceService.CreateOrEditAsync(balances, dateStart, dateEnd, cancellationToken);
            if (!inventoryBalances.Ok)
            {
                await inventoryTransaction.RollbackAsync(cancellationToken);
                return Operation.Error(inventoryBalances.Error);
            }

            await _unitOfWork.SaveChangesAsync();

            if (_unitOfWork.Result.Exception is not null)
            {
                await inventoryTransaction.RollbackAsync(cancellationToken);
                return Operation.Error(_unitOfWork.Result.Exception.Message);
            }

            await inventoryTransaction.CommitAsync(cancellationToken);

            return true;
        }
    }
}