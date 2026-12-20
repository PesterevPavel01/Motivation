using Microsoft.AspNetCore.Authentication;

namespace Motivation.HRWeb.Definitions.OpenIddict;

/// <summary>
/// Обрабатывает ошибки удалённой OIDC-аутентификации: выполняет однократный авто-повтор при протухшей correlation-куке
/// и безопасно перенаправляет на /Error при повторном или невосстановимом сбое.
/// </summary>
public sealed class OidcRemoteFailureHandler(ILogger<OidcRemoteFailureHandler> logger)
{
    private const string RetryCookieName = ".Motivation.HRWeb.OidcRetry";

    public Task HandleAsync(RemoteFailureContext context)
    {
        var error = context.Request.Query["error"].ToString();
        var errorDescription = context.Request.Query["error_description"].ToString();

        if (ShouldRetrySilently(context, error))
        {
            SetRetryCookie(context.HttpContext);
            logger.LogWarning(
                context.Failure,
                "Stale OIDC correlation detected on {Path}; retrying authentication flow once.",
                context.Request.Path);

            context.Response.Redirect(BuildLoginRetryUrl(context.Properties?.RedirectUri));
            context.HandleResponse();
            return Task.CompletedTask;
        }

        ClearRetryCookie(context.HttpContext);
        logger.LogError(
            context.Failure,
            "OIDC remote authentication failure on {Path}. OAuthError: {OAuthError}, Description: {OAuthErrorDescription}",
            context.Request.Path,
            string.IsNullOrWhiteSpace(error) ? "<none>" : error,
            string.IsNullOrWhiteSpace(errorDescription) ? "<none>" : errorDescription);

        context.Response.Redirect("/Error");
        context.HandleResponse();
        return Task.CompletedTask;
    }

    public void ClearRetryCookie(HttpContext httpContext)
    {
        if (httpContext.Request.Cookies.ContainsKey(RetryCookieName))
        {
            httpContext.Response.Cookies.Delete(RetryCookieName, new CookieOptions { Path = "/" });
        }
    }

    private static bool ShouldRetrySilently(RemoteFailureContext context, string oauthError)
    {
        if (!string.IsNullOrWhiteSpace(oauthError))
            return false;

        if (context.Request.Cookies.ContainsKey(RetryCookieName))
            return false;

        var message = context.Failure?.Message;
        if (string.IsNullOrWhiteSpace(message))
            return false;

        return message.Contains("Correlation failed", StringComparison.OrdinalIgnoreCase)
            || message.Contains("Unable to unprotect the message.State", StringComparison.OrdinalIgnoreCase)
            || message.Contains("nonce", StringComparison.OrdinalIgnoreCase);
    }

    private static void SetRetryCookie(HttpContext httpContext)
    {
        httpContext.Response.Cookies.Append(RetryCookieName, "1", new CookieOptions
        {
            Path = "/",
            HttpOnly = true,
            Secure = httpContext.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromSeconds(60)
        });
    }

    private static string BuildLoginRetryUrl(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith('/'))
            return "/authentication/login";

        return $"/authentication/login?returnUrl={Uri.EscapeDataString(returnUrl)}";
    }
}
