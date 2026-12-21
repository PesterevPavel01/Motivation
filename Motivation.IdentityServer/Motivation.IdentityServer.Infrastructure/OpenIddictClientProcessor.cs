using Microsoft.Extensions.Logging;
using Motivation.IdentityServer.Domain.Interfaces;
using OpenIddict.Abstractions;

namespace Motivation.IdentityServer.Infrastructure;

public sealed class OpenIddictClientProcessor(
    IEnumerable<IIdentityClientConfiguration<OpenIddictApplicationDescriptor>> clientConfigurations,
    IOpenIddictApplicationManager manager,
    ILogger<OpenIddictClientProcessor> logger) : IIdentityClientProcessor
{
    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        foreach (var configuration in clientConfigurations)
        {
            var descriptor = configuration.GetDescriptor();
            EnsureClientType(descriptor);

            if (string.IsNullOrWhiteSpace(descriptor.ClientId))
                continue;

            var existingClient = await manager.FindByClientIdAsync(descriptor.ClientId, cancellationToken);
            if (existingClient is null)
            {
                await manager.CreateAsync(descriptor, cancellationToken);
                continue;
            }

            await TryUpdateExistingClientAsync(existingClient, descriptor, cancellationToken);
        }
    }

    private async Task TryUpdateExistingClientAsync(
        object existingClient,
        OpenIddictApplicationDescriptor descriptor,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!await NeedsUpdateAsync(existingClient, descriptor, cancellationToken))
                return;

            await manager.UpdateAsync(existingClient, descriptor, cancellationToken);
            logger.LogInformation("Updated OpenIddict client '{ClientId}'.", descriptor.ClientId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to update OpenIddict client '{ClientId}'; keeping existing DB configuration.", descriptor.ClientId);
        }
    }

    private async Task<bool> NeedsUpdateAsync(
        object existingClient,
        OpenIddictApplicationDescriptor descriptor,
        CancellationToken cancellationToken)
    {
        var currentRedirectUris = await manager.GetRedirectUrisAsync(existingClient, cancellationToken);
        var currentPostLogoutUris = await manager.GetPostLogoutRedirectUrisAsync(existingClient, cancellationToken);
        var currentPermissions = await manager.GetPermissionsAsync(existingClient, cancellationToken);

        return !SetEquals(currentRedirectUris, descriptor.RedirectUris.Select(u => u.AbsoluteUri))
            || !SetEquals(currentPostLogoutUris, descriptor.PostLogoutRedirectUris.Select(u => u.AbsoluteUri))
            || !SetEquals(currentPermissions, descriptor.Permissions);
    }

    private static void EnsureClientType(OpenIddictApplicationDescriptor descriptor)
    {
        if (!string.IsNullOrEmpty(descriptor.ClientType))
            return;

        descriptor.ClientType = string.IsNullOrEmpty(descriptor.ClientSecret)
            ? OpenIddictConstants.ClientTypes.Public
            : OpenIddictConstants.ClientTypes.Confidential;
    }

    private static bool SetEquals(IEnumerable<string> current, IEnumerable<string> expected) =>
        new HashSet<string>(current, StringComparer.Ordinal).SetEquals(expected);
}
