using Motivation.IdentityServer.Domain.Base;
using OpenIddict.Abstractions;
using System.Security.Claims;

namespace Motivation.IdentityServer.Web.Definitions.OpenIddict;

/// <summary>
/// Единое правило распределения клеймов пользователя между AccessToken и IdentityToken.
/// </summary>
public static class OpenIddictClaimDestinations
{
    public static void Apply(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);
        principal.SetDestinations(ResolveDestinations);
    }

    private static IEnumerable<string> ResolveDestinations(Claim claim) => claim.Type switch
    {
        OpenIddictConstants.Claims.Name or
        OpenIddictConstants.Claims.GivenName or
        OpenIddictConstants.Claims.FamilyName or
        OpenIddictConstants.Claims.MiddleName
            when claim.Subject!.HasScope(OpenIddictConstants.Scopes.Profile) =>
            [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],

        AppData.EmployeeCodeClaim or OpenIddictConstants.Claims.Role =>
            [OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken],

        "secret_value" => Array.Empty<string>(),

        _ => [OpenIddictConstants.Destinations.AccessToken]
    };
}
