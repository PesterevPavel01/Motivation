using Calabonga.OperationResults;

namespace Motivation.AnaliticsCore.SyncService.Application.Interfaces
{
    public interface IExecutor<TDto>
        where TDto : class
    {
        Task<Operation<bool, string>> ExecuteAsync(TDto model, CancellationToken cancellationToken);
    }
}
