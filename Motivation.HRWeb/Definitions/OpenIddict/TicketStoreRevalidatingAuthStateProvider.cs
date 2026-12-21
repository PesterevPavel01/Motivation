using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace Motivation.HRWeb.Definitions.OpenIddict;

/// <summary>
/// Периодически проверяет, что серверный тикет текущей Blazor-сессии ещё не удалён из ITicketStore.
/// Закрывает доступ во второй вкладке после выхода пользователя в первой.
/// </summary>
public sealed class TicketStoreRevalidatingAuthStateProvider(
    ILoggerFactory loggerFactory,
    ITicketStore ticketStore)
    : RevalidatingServerAuthenticationStateProvider(loggerFactory)
{
    protected override TimeSpan RevalidationInterval => TimeSpan.FromSeconds(10);

    protected override async Task<bool> ValidateAuthenticationStateAsync(
        AuthenticationState authenticationState,
        CancellationToken cancellationToken)
    {
        var user = authenticationState.User;
        if (user.Identity?.IsAuthenticated != true)
            return false;

        var sessionId = user.FindFirst(MemoryCacheTicketStore.SessionIdClaimType)?.Value;
        if (string.IsNullOrWhiteSpace(sessionId))
            return false;

        var ticket = await ticketStore.RetrieveAsync(sessionId);
        return ticket is not null;
    }
}
