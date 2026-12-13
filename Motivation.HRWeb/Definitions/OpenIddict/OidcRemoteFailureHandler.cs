using Microsoft.AspNetCore.Authentication;

namespace Motivation.HRWeb.Definitions.OpenIddict;

/// <summary>
/// Обрабатывает ошибки удалённой OIDC-аутентификации с записью причины в лог и безопасным редиректом на страницу ошибки.
/// </summary>
public sealed class OidcRemoteFailureHandler(ILogger<OidcRemoteFailureHandler> logger)
{
    public Task HandleAsync(RemoteFailureContext context)
    {
        var error = context.Request.Query["error"].ToString();
        var errorDescription = context.Request.Query["error_description"].ToString();

        logger.LogError(
            context.Failure,
            "OIDC remote authentication failure on {Path}. OAuthError: {OAuthError}, Description: {OAuthErrorDescription}",
            context.Request.Path,
            string.IsNullOrWhiteSpace(error) ? "<none>" : error,
            string.IsNullOrWhiteSpace(errorDescription) ? "<none>" : errorDescription);

        // Редирект на /Error вместо /authentication/login защищает от бесконечного цикла
        context.Response.Redirect("/Error");
        context.HandleResponse();
        return Task.CompletedTask;
    }
}
