using Calabonga.OperationResults;
using Motivation.AnaliticsCore.SyncService.Application.Interfaces;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.QueueEvents;
using Rebus.Bus;
using System.Diagnostics;

namespace Motivation.AnaliticsCore.SyncService.Application.Executor
{
    public sealed class SyncExecutor : IExecutor<SyncDto>
    {
        private readonly IEnumerable<ISyncStep> _syncSteps;
        private readonly IBus _bus;
        private readonly ILogger<SyncExecutor> _logger;
        private readonly IChangeTrackerCleaner _changeTrackerCleaner;

        public SyncExecutor(
            IEnumerable<ISyncStep> steps,
            IBus bus,
            ILogger<SyncExecutor> logger,
            IChangeTrackerCleaner changeTrackerCleaner)
        {
            _syncSteps = steps.OrderBy(x => x.OrderIndex);
            _bus = bus;
            _logger = logger;
            _changeTrackerCleaner = changeTrackerCleaner;
        }

        public async Task<Operation<bool, string>> ExecuteAsync(SyncDto model, CancellationToken cancellationToken)
        {
            var totalStopwatch = Stopwatch.StartNew();

            foreach (var syncStep in _syncSteps)
            {
                var stepName = syncStep.GetType().Name;
                var stepStopwatch = Stopwatch.StartNew();

                var result = await syncStep.ExecuteAsync(model, model.DateStart, model.DateEnd, cancellationToken);
                stepStopwatch.Stop();

                if (!result.Ok)
                {
                    _logger.LogError(
                        "Step {StepName} (#{OrderIndex}) failed after {ElapsedMs} ms: {Error}",
                        stepName,
                        syncStep.OrderIndex,
                        stepStopwatch.ElapsedMilliseconds,
                        result.Error);

                    return Operation.Error($"Step {syncStep.OrderIndex} failed: {result.Error}");
                }

                _logger.LogInformation(
                    "Step {StepName} (#{OrderIndex}) completed in {ElapsedMs} ms",
                    stepName,
                    syncStep.OrderIndex,
                    stepStopwatch.ElapsedMilliseconds);

                _changeTrackerCleaner.Clear();
            }

            totalStopwatch.Stop();
            _logger.LogInformation("All sync steps completed in {TotalElapsedMs} ms", totalStopwatch.ElapsedMilliseconds);

            await _bus.Publish(new SourceDataSyncedQueueEvent(model.DateStart, model.DateEnd));
            _logger.LogInformation("Message {@SourceDataSyncedQueueEvent} sent!", typeof(SourceDataSyncedQueueEvent).Name);
            return true;
        }
    }
}