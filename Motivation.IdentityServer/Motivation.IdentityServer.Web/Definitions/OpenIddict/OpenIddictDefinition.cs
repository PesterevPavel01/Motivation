using Calabonga.AspNetCore.AppDefinitions;
using Microsoft.AspNetCore.DataProtection;
using Motivation.IdentityServer.Domain.Base;
using Motivation.IdentityServer.Domain.Configuration;
using Motivation.IdentityServer.Infrastructure;
using Motivation.IdentityServer.Web.HostedServices;
using OpenIddict.Abstractions;
using System.Security.Cryptography.X509Certificates;

namespace Motivation.IdentityServer.Web.Definitions.OpenIddict;

public class OpenIddictDefinition : AppDefinition
{
    public override void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddOpenIddict()
            .AddCore(options =>
            {
                options.UseEntityFrameworkCore()
                    .UseDbContext<ApplicationDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            })
            .AddServer(options =>
            {
                options
                    .AllowAuthorizationCodeFlow()
                    .AllowPasswordFlow()
                    .AllowClientCredentialsFlow()
                    .AllowRefreshTokenFlow()
                    .RequireProofKeyForCodeExchange();

                options
                    .SetAuthorizationEndpointUris("connect/authorize")
                    .SetIntrospectionEndpointUris("connect/introspect")
                    .SetEndSessionEndpointUris("connect/logout")
                    .SetTokenEndpointUris("connect/token")
                    .SetUserInfoEndpointUris("connect/userinfo");

                options.RegisterScopes(
                    OpenIddictConstants.Scopes.Email,
                    OpenIddictConstants.Scopes.Profile,
                    OpenIddictConstants.Scopes.Roles,
                    OpenIddictConstants.Scopes.OfflineAccess,
                    AppData.ScopeApi,
                    "custom",
                    AppData.ScopeSync,
                    AppData.AudienceApi);

                options.RegisterAudiences(AppData.AudienceApi);

                var useDevCerts = builder.Configuration.GetValue<bool>("AuthServer:DevCertificates");
                if (useDevCerts)
                {
                    options
                        .AddDevelopmentEncryptionCertificate()
                        .AddDevelopmentSigningCertificate()
                        .DisableAccessTokenEncryption();
                }
                else
                {
                    var certPath = builder.Configuration["AuthServer:Certificate:Path"]
                        ?? throw new InvalidOperationException("AuthServer:Certificate:Path is not configured.");
                    var certPassword = builder.Configuration["AuthServer:Certificate:Password"];

                    var cert = X509CertificateLoader.LoadPkcs12FromFile(
                        certPath,
                        certPassword,
                        X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);

                    options
                        .AddEncryptionCertificate(cert)
                        .AddSigningCertificate(cert)
                        .DisableAccessTokenEncryption();
                }

                options.UseAspNetCore()
                    .EnableEndSessionEndpointPassthrough()
                    .EnableTokenEndpointPassthrough()
                    .EnableAuthorizationEndpointPassthrough()
                    .DisableTransportSecurityRequirement();

                var issuerUri = builder.Configuration["AuthServer:IssuerUri"];
                if (!string.IsNullOrEmpty(issuerUri))
                {
                    options.SetIssuer(new Uri(issuerUri));
                }
            })
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.UseAspNetCore();
            });

        builder.Services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo("/app/keys"))
            .SetApplicationName("MotivationIdentityServer");

        builder.Services.AddHostedService<OpenIddictWorker>();

        builder.Services.Configure<AuthServerConfiguration>(
            builder.Configuration.GetSection("AuthServer"));
    }
}
