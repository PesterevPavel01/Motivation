using Calabonga.OperationResults;
using Mediator;
using Motivation.HRWeb.Application.Clients;
using Motivation.HRWeb.Application.Clients.Models;

namespace Motivation.HRWeb.Application.Messages.AccountMessages;

/// <summary>
/// Команда регистрации нового пользователя с ролью Employee через IdentityServer.
/// </summary>
public static class RegisterEmployeeUser
{
    public sealed record Request(RegisterUserRequestDto Model)
        : IRequest<Operation<RegisteredUserDto?, string>>;

    public sealed class Handler(IdentityApiClient identityClient)
        : IRequestHandler<Request, Operation<RegisteredUserDto?, string>>
    {
        public async ValueTask<Operation<RegisteredUserDto?, string>> Handle(
            Request request,
            CancellationToken cancellationToken)
            => await identityClient.RegisterAsync(request.Model, cancellationToken);
    }
}
