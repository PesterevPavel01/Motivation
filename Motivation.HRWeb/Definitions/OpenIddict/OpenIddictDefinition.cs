using Calabonga.AspNetCore.AppDefinitions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Motivation.HRWeb.Extensions;

namespace Motivation.HRWeb.Definitions.OpenIddict;

public class OpenIddictDefinition : AppDefinition
{
    private const string AuthCookieName = ".Motivation.HRWeb.Auth";

    public override void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<OidcRemoteFailureHandler>();
        builder.Services.AddSingleton<ITicketStore, MemoryCacheTicketStore>();
        builder.Services.AddScoped<AuthenticationStateProvider, TicketStoreRevalidatingAuthStateProvider>();

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = AppData.OidcSchemeName;
        })
        .AddOpenIdConnect(AppData.OidcSchemeName, options => ConfigureOidcOptions(builder.Configuration, options))
        .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, ConfigureCookieOptions);

        builder.Services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
            .Configure<ITicketStore>((options, ticketStore) => options.SessionStore = ticketStore);

        ConfigureDataProtection(builder.Services);

        builder.Services.ConfigureCookieOidcRefresh(
            CookieAuthenticationDefaults.AuthenticationScheme,
            AppData.OidcSchemeName);
    }

    private static void ConfigureOidcOptions(IConfiguration configuration, OpenIdConnectOptions options)
    {
        configuration.GetSection("OpenIDConnectSettings").Bind(options);
        options.MetadataAddress = configuration["OpenIDConnectSettings:MetadataAddress"];
        options.CallbackPath = "/signin-oidc";
        options.SignedOutCallbackPath = "/signout-callback-oidc";
        options.SignedOutRedirectUri = "/";
        options.RemoteAuthenticationTimeout = TimeSpan.FromHours(1);
        options.RefreshInterval = TimeSpan.FromSeconds(5);

        ConfigureTransientCookie(options.CorrelationCookie);
        ConfigureTransientCookie(options.NonceCookie);

        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.ResponseMode = OpenIdConnectResponseMode.Query;
        options.RequireHttpsMetadata = false;
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = true;
        options.MapInboundClaims = false;
        options.Scope.Add("offline_access");
        options.TokenValidationParameters = new TokenValidationParameters { NameClaimType = "name", RoleClaimType = "role" };
        options.BackchannelHttpHandler = new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true };
        options.Events = CreateOidcEvents();
    }

    private static void ConfigureTransientCookie(CookieBuilder cookie)
    {
        cookie.Path = "/";
        cookie.SameSite = SameSiteMode.Lax;
        cookie.SecurePolicy = CookieSecurePolicy.Always;
        cookie.HttpOnly = true;
    }

    private static OpenIdConnectEvents CreateOidcEvents() => new()
    {
        OnRemoteFailure = context =>
            context.HttpContext.RequestServices.GetRequiredService<OidcRemoteFailureHandler>().HandleAsync(context),
        OnTicketReceived = HandleTicketReceived,
        OnRedirectToIdentityProvider = context => SetIssuerEndpoint(context, "/connect/authorize"),
        OnRedirectToIdentityProviderForSignOut = context => SetIssuerEndpoint(context, "/connect/logout")
    };

    private static Task HandleTicketReceived(TicketReceivedContext context)
    {
        context.HttpContext.RequestServices.GetRequiredService<OidcRemoteFailureHandler>().ClearRetryCookie(context.HttpContext);
        if (context.Properties is null)
            return Task.CompletedTask;

        var tokensToKeep = context.Properties.GetTokens()
            .Where(token => token.Name is "access_token" or "refresh_token" or "expires_at" or "id_token")
            .ToList();

        context.Properties.StoreTokens(tokensToKeep);
        return Task.CompletedTask;
    }

    private static Task SetIssuerEndpoint(RedirectContext context, string endpointPath)
    {
        var authority = context.Options.Authority?.TrimEnd('/');
        if (!string.IsNullOrEmpty(authority))
            context.ProtocolMessage.IssuerAddress = authority + endpointPath;

        return Task.CompletedTask;
    }

    private static void ConfigureCookieOptions(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = AuthCookieName;
        options.Cookie.Path = "/";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.Cookie.MaxAge = TimeSpan.FromDays(1);
        options.LoginPath = "/authentication/login";
        options.LogoutPath = "/authentication/logout";
        options.AccessDeniedPath = "/access-denied";
    }

    private static void ConfigureDataProtection(IServiceCollection services)
    {
        services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo("/app/keys"))
            .SetApplicationName("MotivationHRWeb")
            .AddKeyManagementOptions(options =>
            {
                options.NewKeyLifetime = TimeSpan.FromDays(90);
                options.AutoGenerateKeys = true;
            });
    }
}