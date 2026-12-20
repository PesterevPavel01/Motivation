using Calabonga.OperationResults;
using Mediator;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Motivation.IdentityServer.Infrastructure;
using Motivation.IdentityServer.Web.Definitions.OpenIddict;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;

namespace Motivation.IdentityServer.Web.Application.Messaging.EventItemMessages.Queries;

/// <summary>
/// Обработчик обновления токенов по grant_type=refresh_token.
/// </summary>
public sealed class GetRefreshToken
{
    public record Request(HttpContext HttpContext) : IRequest<Operation<ClaimsPrincipal, string>>;

    public sealed class Handler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IOpenIddictScopeManager scopeManager)
        : IRequestHandler<Request, Operation<ClaimsPrincipal, string>>
    {
        public async ValueTask<Operation<ClaimsPrincipal, string>> Handle(
            Request request,
            CancellationToken cancellationToken)
        {
            var httpContext = request.HttpContext;
            var oidcRequest = httpContext.GetOpenIddictServerRequest();
            if (oidcRequest is null || !oidcRequest.IsRefreshTokenGrantType())
                return Operation.Error("Invalid grant type");

            var authResult = await httpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            if (!authResult.Succeeded || authResult.Principal is null)
                return Operation.Error("The refresh token is no longer valid.");

            var user = await ValidateUserAsync(authResult.Principal);
            if (user is null)
                return Operation.Error("The user is no longer allowed to sign in.");

            return await BuildRefreshedPrincipalAsync(user, authResult.Principal, cancellationToken);
        }

        private async Task<ApplicationUser?> ValidateUserAsync(ClaimsPrincipal tokenPrincipal)
        {
            var subject = tokenPrincipal.GetClaim(OpenIddictConstants.Claims.Subject);
            if (string.IsNullOrWhiteSpace(subject))
                return null;

            var user = await userManager.FindByIdAsync(subject);
            if (user is null || !await signInManager.CanSignInAsync(user))
                return null;

            if (userManager.SupportsUserLockout && await userManager.IsLockedOutAsync(user))
                return null;

            return user;
        }

        private async Task<ClaimsPrincipal> BuildRefreshedPrincipalAsync(
            ApplicationUser user,
            ClaimsPrincipal tokenPrincipal,
            CancellationToken cancellationToken)
        {
            var principal = await signInManager.CreateUserPrincipalAsync(user);
            principal.SetScopes(tokenPrincipal.GetScopes());
            principal.SetResources(
                await scopeManager.ListResourcesAsync(principal.GetScopes()).ToListAsync(cancellationToken));

            if (tokenPrincipal.GetAuthorizationId() is { } authorizationId)
                principal.SetAuthorizationId(authorizationId);

            OpenIddictClaimDestinations.Apply(principal);
            return principal;
        }
    }
}
