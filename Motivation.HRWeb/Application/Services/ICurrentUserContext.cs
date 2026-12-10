namespace Motivation.HRWeb.Application.Services;

/// <summary>
/// Контекст текущего аутентифицированного пользователя в Blazor InteractiveServer.
/// </summary>
public interface ICurrentUserContext
{
    Task<bool> IsEmployeeOnlyAsync();
    Task<string> GetEmployeeDisplayNameAsync();
    Task<string?> GetEmployeeCodeAsync();
}
