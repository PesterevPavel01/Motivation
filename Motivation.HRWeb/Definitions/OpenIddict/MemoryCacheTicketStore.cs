using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace Motivation.HRWeb.Definitions.OpenIddict;

/// <summary>
/// Хранит аутентификационные тикеты (включая OIDC-токены) в серверной памяти,
/// оставляя в браузерной куке только короткий идентификатор сессии.
/// </summary>
public sealed class MemoryCacheTicketStore(IMemoryCache memoryCache) : ITicketStore
{
    public const string SessionIdClaimType = "hrweb_sid";

    private const string KeyPrefix = "hrweb-auth-ticket:";
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromHours(12);

    public async Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var key = $"{KeyPrefix}{Guid.NewGuid():N}";
        await RenewAsync(key, ticket);
        return key;
    }

    public Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        EnsureSessionIdClaim(ticket.Principal, key);
        var serialized = TicketSerializer.Default.Serialize(ticket);
        memoryCache.Set(key, serialized, CreateEntryOptions(ticket));
        return Task.CompletedTask;
    }

    public Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        if (!memoryCache.TryGetValue(key, out byte[]? serialized) || serialized is null)
            return Task.FromResult<AuthenticationTicket?>(null);

        return Task.FromResult(TicketSerializer.Default.Deserialize(serialized));
    }

    public Task RemoveAsync(string key)
    {
        memoryCache.Remove(key);
        return Task.CompletedTask;
    }

    private static void EnsureSessionIdClaim(ClaimsPrincipal principal, string key)
    {
        if (principal.Identity is not ClaimsIdentity identity)
            return;

        foreach (var existing in identity.FindAll(SessionIdClaimType).ToList())
            identity.RemoveClaim(existing);

        identity.AddClaim(new Claim(SessionIdClaimType, key));
    }

    private static MemoryCacheEntryOptions CreateEntryOptions(AuthenticationTicket ticket)
    {
        var options = new MemoryCacheEntryOptions();
        if (ticket.Properties.ExpiresUtc is { } expiresUtc)
            options.SetAbsoluteExpiration(expiresUtc);
        else
            options.SetSlidingExpiration(DefaultExpiration);

        return options;
    }
}
