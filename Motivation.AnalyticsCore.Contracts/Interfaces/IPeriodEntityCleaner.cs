namespace Motivation.AnalyticsCore.Contracts.Interfaces;

public interface IPeriodEntityCleaner
{
    Task<int> DeleteReceivablesAsync(
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken = default);

    Task<int> DeleteInventoryBalancesAsync(
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken = default);
}