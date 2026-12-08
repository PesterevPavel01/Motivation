using Calabonga.OperationResults;
using Motivation.Contracts.Dto.CalculateDto;

namespace Motivation.KpiExternalSourceCalculator.Interfaces;

public interface IExternalKpiDataProvider
{
    string SourceKey { get; }

    Task<Operation<decimal, string>> GetValueAsync(
        KpiCalculationTask task,
        CancellationToken cancellationToken = default);
}
