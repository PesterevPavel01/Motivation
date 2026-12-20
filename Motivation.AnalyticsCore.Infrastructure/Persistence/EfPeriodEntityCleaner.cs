using Microsoft.EntityFrameworkCore;
using Motivation.AnalyticsCore.Contracts.Interfaces;
using Motivation.AnalyticsCore.Domain.Entities;

namespace Motivation.AnalyticsCore.Infrastructure.Persistence;

public sealed class EfPeriodEntityCleaner(AnalyticsCoreDbContext dbContext) : IPeriodEntityCleaner
{
    public Task<int> DeleteReceivablesAsync(
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken = default)
    {
        var startUtc = NormalizeUtc(dateStart);
        var endUtc = NormalizeUtc(dateEnd);

        return dbContext.Set<Receivable>()
            .Where(x => x.AsOfDate >= startUtc && x.AsOfDate <= endUtc)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public Task<int> DeleteInventoryBalancesAsync(
        DateTime dateStart,
        DateTime dateEnd,
        CancellationToken cancellationToken = default)
    {
        var startUtc = NormalizeUtc(dateStart);
        var endUtc = NormalizeUtc(dateEnd);

        return dbContext.Set<InventoryBalance>()
            .Where(x => x.AsOfDate >= startUtc && x.AsOfDate <= endUtc)
            .ExecuteDeleteAsync(cancellationToken);
    }

    private static DateTime NormalizeUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);
}