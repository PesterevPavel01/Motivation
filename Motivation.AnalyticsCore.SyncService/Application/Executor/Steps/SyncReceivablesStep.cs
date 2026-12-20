using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Motivation.AnaliticsCore.SyncService.Application.Interfaces;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;

namespace Motivation.AnaliticsCore.SyncService.Application.Executor.Steps
{
    public class SyncReceivablesStep : ISyncStep
    {
        private readonly IEntityServices<ReceivableDto> _receivablesService;
        private readonly IUnitOfWork _unitOfWork;

        public SyncReceivablesStep(IEntityServices<ReceivableDto> receivablesService, IUnitOfWork unitOfWork)
        {
            _receivablesService = receivablesService;
            _unitOfWork = unitOfWork;
        }

        public int OrderIndex => 7;

        public async Task<Operation<bool, string>> ExecuteAsync(SyncDto model, DateTime dateStart, DateTime dateEnd, CancellationToken cancellationToken)
        {
            await using var receivableTransaction = await _unitOfWork.BeginTransactionAsync();

            var deleteReceivables = await _receivablesService.DeleteAsync(dateStart, dateEnd);
            if (!deleteReceivables.Ok)
            {
                await receivableTransaction.RollbackAsync(cancellationToken);
                return Operation.Error(deleteReceivables.Error);
            }

            var receivables = new Dictionary<string, ReceivableDto>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in model.Receivables)
            {
                var key = $"{item.Company.Code}|{item.Customer.Code}|{item.AsOfDate:O}";
                receivables[key] = item;
            }

            var receivablesResult = await _receivablesService.CreateOrEditAsync(receivables, dateStart, dateEnd, cancellationToken);
            if (!receivablesResult.Ok)
            {
                await receivableTransaction.RollbackAsync(cancellationToken);
                return Operation.Error(receivablesResult.Error);
            }

            await _unitOfWork.SaveChangesAsync();

            if (_unitOfWork.Result.Exception is not null)
            {
                await receivableTransaction.RollbackAsync(cancellationToken);
                return Operation.Error(_unitOfWork.Result.Exception.Message);
            }

            await receivableTransaction.CommitAsync(cancellationToken);

            return true;
        }
    }
}