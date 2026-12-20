using Motivation.AnalyticsCore.Contracts.Interfaces;

namespace Motivation.AnalyticsCore.Infrastructure.Persistence;

public sealed class EfChangeTrackerCleaner(AnalyticsCoreDbContext dbContext) : IChangeTrackerCleaner
{
    public void Clear() => dbContext.ChangeTracker.Clear();
}