namespace Motivation.HRWeb.Application.Clients.Models;

/// <summary>
/// DTO запроса на регистрацию нового пользователя в IdentityServer.
/// </summary>
public sealed record RegisterUserRequestDto(
    string UserName,
    string FirstName,
    string? SecondName,
    string LastName,
    string EmployeeCode,
    string Password,
    string ConfirmPassword);
