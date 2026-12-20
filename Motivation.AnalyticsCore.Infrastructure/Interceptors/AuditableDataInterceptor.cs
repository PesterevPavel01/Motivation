using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Motivation.AnalyticsCore.Domain.Entities.Base;

namespace Motivation.AnalyticsCore.Infrastructure.Interceptors;

public class AuditableDataInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is null)
        {
            return base.SavingChanges(eventData, result);
        }

        HandleSavingChanges(eventData);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = new CancellationToken())
    {
        if (eventData.Context is null)
        {
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        HandleSavingChanges(eventData);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void HandleSavingChanges(DbContextEventData eventData)
    {
        var context = eventData.Context;
        if (context is null)
        {
            return;
        }

        var nowUtc = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<Auditable>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = NormalizeUtcOrDefault(entry.Entity.CreatedAt, nowUtc);
                entry.Entity.UpdatedAt = NormalizeUtcOrDefault(entry.Entity.UpdatedAt, nowUtc);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = nowUtc;
            }
        }
    }

    private static DateTime NormalizeUtcOrDefault(DateTime value, DateTime fallbackUtc)
    {
        if (value.Year <= 1970)
        {
            return fallbackUtc;
        }

        return value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
    }
}