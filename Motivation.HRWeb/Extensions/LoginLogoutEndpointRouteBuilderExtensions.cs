using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Motivation.HRWeb.Extensions
{
    internal static class LoginLogoutEndpointRouteBuilderExtensions
    {
        internal static IEndpointConventionBuilder MapLoginAndLogout(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("");

            group.MapGet("/login", HandleLogin).AllowAnonymous();

            group.MapPost("/logout", ([FromForm] string? returnUrl)
                => TypedResults.SignOut(GetAuthProperties(returnUrl), [CookieAuthenticationDefaults.AuthenticationScheme, AppData.OidcSchemeName]));

            return group;
        }

        private static IResult HandleLogin(HttpContext httpContext, string? returnUrl)
        {
            if (httpContext.Request.Headers.Accept.ToString().Contains("blazor-enhanced-nav=on", StringComparison.OrdinalIgnoreCase))
            {
                var target = $"{httpContext.Request.PathBase}{httpContext.Request.Path}{httpContext.Request.QueryString}";
                httpContext.Response.Headers["blazor-enhanced-nav-redirect-location"] = target;
                return TypedResults.Empty;
            }

            return TypedResults.Challenge(GetAuthProperties(returnUrl));
        }

        private static AuthenticationProperties GetAuthProperties(string? returnUrl)
        {
            const string pathBase = "/";

            // Prevent open redirects.
            if (string.IsNullOrEmpty(returnUrl))
            {
                returnUrl = pathBase;
            }
            else if (!Uri.IsWellFormedUriString(returnUrl, UriKind.Relative))
            {
                returnUrl = new Uri(returnUrl, UriKind.Absolute).PathAndQuery;
            }
            else if (returnUrl[0] != '/')
            {
                returnUrl = $"{pathBase}{returnUrl}";
            }

            return new AuthenticationProperties { RedirectUri = returnUrl };
        }
    }
}
