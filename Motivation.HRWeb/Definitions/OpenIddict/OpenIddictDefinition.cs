using Calabonga.AspNetCore.AppDefinitions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Motivation.HRWeb.Extensions;

namespace Motivation.HRWeb.Definitions.OpenIddict;

public class OpenIddictDefinition : AppDefinition
{
    public override void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = AppData.OidcSchemeName;
        })
        .AddOpenIdConnect(AppData.OidcSchemeName, options =>
        {
            builder.Configuration.GetSection("OpenIDConnectSettings").Bind(options);
            options.MetadataAddress = builder.Configuration["OpenIDConnectSettings:MetadataAddress"];
            options.CallbackPath = "/signin-oidc";
            options.SignedOutCallbackPath = "/signout-callback-oidc";
            options.SignedOutRedirectUri = "/";

            options.CorrelationCookie.Path = "/";
            options.NonceCookie.Path = "/";
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
            options.CorrelationCookie.HttpOnly = true;

            options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.ResponseType = OpenIdConnectResponseType.Code;
            options.ResponseMode = OpenIdConnectResponseMode.Query;
            options.RequireHttpsMetadata = false;
            options.SaveTokens = true;
            options.GetClaimsFromUserInfoEndpoint = true;
            options.MapInboundClaims = false;
            options.Scope.Add("offline_access");

            options.TokenValidationParameters = new TokenValidationParameters
            {
                NameClaimType = "name",
                RoleClaimType = "role"
            };

            options.BackchannelHttpHandler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };

            options.Events = new OpenIdConnectEvents
            {
                OnRemoteFailure = context =>
                {
                    // Редирект на /Error вместо /authentication/login защищает от бесконечного цикла
                    context.Response.Redirect("/Error");
                    context.HandleResponse();
                    return Task.CompletedTask;
                },
                OnTicketReceived = context =>
                {
                    if (context.Properties is null)
                    {
                        return Task.CompletedTask;
                    }

                    // Сохраняем только нужные токены:
                    // expires_at нужен для ConfigureCookieOidcRefresh,
                    // id_token нужен для корректного выхода (/connect/logout)
                    var tokensToKeep = context.Properties.GetTokens()
                        .Where(token => token.Name is "access_token" or "refresh_token" or "expires_at" or "id_token")
                        .ToList();

                    context.Properties.StoreTokens(tokensToKeep);
                    return Task.CompletedTask;
                },
                OnRedirectToIdentityProvider = context =>
                {
                    var authority = context.Options.Authority?.TrimEnd('/');
                    if (!string.IsNullOrEmpty(authority))
                    {
                        context.ProtocolMessage.IssuerAddress = authority + "/connect/authorize";
                    }
                    return Task.CompletedTask;
                },
                OnRedirectToIdentityProviderForSignOut = context =>
                {
                    var authority = context.Options.Authority?.TrimEnd('/');
                    if (!string.IsNullOrEmpty(authority))
                    {
                        context.ProtocolMessage.IssuerAddress = authority + "/connect/logout";
                    }
                    return Task.CompletedTask;
                }
            };
        })
        .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
        {
            options.Cookie.Name = ".AspNetCore.Cookies";
            options.Cookie.Path = "/";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromHours(12);
            options.Cookie.MaxAge = TimeSpan.FromDays(1);
            options.LoginPath = "/authentication/login";
            options.LogoutPath = "/authentication/logout";
        });

        builder.Services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo("/app/keys"))
            .SetApplicationName("MotivationHRWeb")
            .AddKeyManagementOptions(options =>
            {
                options.NewKeyLifetime = TimeSpan.FromDays(90);
                options.AutoGenerateKeys = true;
            });

        builder.Services.ConfigureCookieOidcRefresh(
            CookieAuthenticationDefaults.AuthenticationScheme,
            AppData.OidcSchemeName);
    }
}