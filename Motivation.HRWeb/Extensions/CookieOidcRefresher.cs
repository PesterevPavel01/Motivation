using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Motivation.HRWeb.Definitions.OpenIddict;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Motivation.HRWeb.Extensions
{
    /// <summary>
    /// https://github.com/dotnet/aspnetcore/issues/8175
    /// </summary>
    /// <param name="oidcOptionsMonitor"></param>
    internal sealed class CookieOidcRefresher(
        IOptionsMonitor<OpenIdConnectOptions> oidcOptionsMonitor,
        ILogger<CookieOidcRefresher> logger)
    {
        private readonly OpenIdConnectProtocolValidator _oidcTokenValidator = new()
        {
            // We no longer have the original nonce cookie which is deleted at the end of the authorization code flow having served its purpose.
            // Even if we had the nonce, it's likely expired. It's not intended for refresh requests. Otherwise, we'd use oidcOptions.ProtocolValidator.
            RequireNonce = false,
        };

        public async Task ValidateOrRefreshCookieAsync(CookieValidatePrincipalContext validateContext, string oidcScheme)
        {
            var accessTokenExpirationText = validateContext.Properties.GetTokenValue("expires_at");
            if (!DateTimeOffset.TryParse(accessTokenExpirationText, out var accessTokenExpiration))
            {
                return;
            }

            var oidcOptions = oidcOptionsMonitor.Get(oidcScheme);
            var now = oidcOptions.TimeProvider!.GetUtcNow();
            if (now + TimeSpan.FromMinutes(5) < accessTokenExpiration)
            {
                return;
            }

            try
            {
                await RefreshTokensAsync(validateContext, oidcOptions, now);
            }
            catch (OperationCanceledException) when (validateContext.HttpContext.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OIDC cookie token refresh threw an exception; rejecting stale principal for clean re-login.");
                validateContext.RejectPrincipal();
            }
        }

        private async Task RefreshTokensAsync(
            CookieValidatePrincipalContext validateContext,
            OpenIdConnectOptions oidcOptions,
            DateTimeOffset now)
        {

            var oidcConfiguration = await oidcOptions.ConfigurationManager!.GetConfigurationAsync(validateContext.HttpContext.RequestAborted);
            var tokenEndpoint = oidcConfiguration.TokenEndpoint ?? throw new InvalidOperationException("Cannot refresh cookie. TokenEndpoint missing!");

            var currentRefreshToken = validateContext.Properties.GetTokenValue("refresh_token");
            using var refreshResponse = await oidcOptions.Backchannel.PostAsync(tokenEndpoint,
                new FormUrlEncodedContent(new Dictionary<string, string?>()
                {
                    ["grant_type"] = "refresh_token",
                    ["client_id"] = oidcOptions.ClientId,
                    ["client_secret"] = oidcOptions.ClientSecret,
                    ["scope"] = string.Join(" ", oidcOptions.Scope),
                    ["refresh_token"] = currentRefreshToken,
                }));

            if (!refreshResponse.IsSuccessStatusCode)
            {
                logger.LogWarning("OIDC token refresh returned HTTP {StatusCode}; rejecting principal.", (int)refreshResponse.StatusCode);
                validateContext.RejectPrincipal();
                return;
            }

            var refreshJson = await refreshResponse.Content.ReadAsStringAsync();
            var message = new OpenIdConnectMessage(refreshJson);

            var validationParameters = oidcOptions.TokenValidationParameters.Clone();
            if (oidcOptions.ConfigurationManager is BaseConfigurationManager baseConfigurationManager)
            {
                validationParameters.ConfigurationManager = baseConfigurationManager;
            }
            else
            {
                validationParameters.ValidIssuer = oidcConfiguration.Issuer;
                validationParameters.IssuerSigningKeys = oidcConfiguration.SigningKeys;
            }

            var validationResult = await oidcOptions.TokenHandler.ValidateTokenAsync(message.IdToken, validationParameters);

            if (!validationResult.IsValid)
            {
                logger.LogWarning(validationResult.Exception, "Refreshed OIDC id_token failed validation; rejecting principal.");
                validateContext.RejectPrincipal();
                return;
            }

            var validatedIdToken = JwtSecurityTokenConverter.Convert(validationResult.SecurityToken as JsonWebToken);
            validatedIdToken.Payload["nonce"] = null;
            _oidcTokenValidator.ValidateTokenResponse(new()
            {
                ProtocolMessage = message,
                ClientId = oidcOptions.ClientId,
                ValidatedIdToken = validatedIdToken,
            });

            if (validateContext.Principal?.FindFirst(MemoryCacheTicketStore.SessionIdClaimType) is { } sidClaim)
            {
                validationResult.ClaimsIdentity.AddClaim(sidClaim);
            }

            validateContext.ShouldRenew = true;
            validateContext.ReplacePrincipal(new ClaimsPrincipal(validationResult.ClaimsIdentity));

            var expiresIn = int.Parse(message.ExpiresIn, NumberStyles.Integer, CultureInfo.InvariantCulture);
            var expiresAt = now + TimeSpan.FromSeconds(expiresIn);
            validateContext.Properties.StoreTokens([
                new() { Name = "access_token", Value = message.AccessToken },
                new() { Name = "id_token", Value = message.IdToken },
                new() { Name = "refresh_token", Value = message.RefreshToken ?? currentRefreshToken ?? string.Empty },
                new() { Name = "token_type", Value = message.TokenType },
                new() { Name = "expires_at", Value = expiresAt.ToString("o", CultureInfo.InvariantCulture) },
            ]);
        }
    }
}