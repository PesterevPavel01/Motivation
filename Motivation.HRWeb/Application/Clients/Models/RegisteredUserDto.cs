namespace Motivation.HRWeb.Application.Clients.Models;

/// <summary>
/// DTO ответа IdentityServer с профилем созданного пользователя.
/// </summary>
public sealed record RegisteredUserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    List<string>? Roles);
