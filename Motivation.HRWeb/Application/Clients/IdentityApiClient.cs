using Calabonga.OperationResults;
using Motivation.HRWeb.Application.Clients.Base;
using Motivation.HRWeb.Application.Clients.Models;

namespace Motivation.HRWeb.Application.Clients;

/// <summary>
/// HTTP-клиент для обращения к эндпоинтам Motivation.IdentityServer.
/// </summary>
public sealed class IdentityApiClient : BaseApiClient
{
    public IdentityApiClient(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
        : base(httpClientFactory, httpContextAccessor, configuration, "IdentityServer")
    {
    }

    public Task<Operation<RegisteredUserDto?, string>> RegisterAsync(
        RegisterUserRequestDto dto,
        CancellationToken cancellationToken)
        => SendAsync<RegisteredUserDto>(HttpMethod.Post, "/api/profiles/register", dto, cancellationToken);
}
