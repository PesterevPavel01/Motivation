
using Calabonga.AspNetCore.AppDefinitions;
using Calabonga.OperationResults;
using Mediator;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Motivation.IdentityServer.Web.Application.Messaging.EventItemMessages.Queries;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;

namespace Motivation.IdentityServer.Web.Endpoints;

/// <summary>
/// Token Endpoint for OpenIddict
/// </summary>
public sealed class TokenEndpoints : AppDefinition
{
    public override void ConfigureApplication(WebApplication app) =>
        app.MapPost("~/connect/token", HandleTokenRequestAsync)
            .AllowAnonymous();

    private static async Task<IResult> HandleTokenRequestAsync(
        [FromServices] IMediator mediator,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var request = httpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        if (request.IsClientCredentialsGrantType())
            return ToSignInResult(await mediator.Send(new GetClientCredentialsToken.Request(httpContext), cancellationToken), new AuthenticationProperties());

        if (request.IsPasswordGrantType())
            return ToSignInResult(await mediator.Send(new GetPasswordGrandTypeToken.Request(httpContext), cancellationToken));

        if (request.IsAuthorizationCodeGrantType())
            return ToSignInResult(await mediator.Send(new GetAuthorizationCodeGrandTypeToken.Request(httpContext), cancellationToken));

        if (request.IsRefreshTokenGrantType())
            return ToSignInResult(await mediator.Send(new GetRefreshToken.Request(httpContext), cancellationToken));

        return Results.Problem("The specified grant type is not supported.");
    }

    private static IResult ToSignInResult(
        Operation<ClaimsPrincipal, string> result,
        AuthenticationProperties? properties = null)
    {
        if (!result.Ok)
            return Results.BadRequest(new { error = result.Error });

        return Results.SignIn(result.Result!, properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }
}
