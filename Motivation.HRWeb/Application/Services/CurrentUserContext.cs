using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Motivation.HRWeb.Application.Services;

/// <inheritdoc />
public sealed class CurrentUserContext(AuthenticationStateProvider authStateProvider)
    : ICurrentUserContext
{
    private const string EmployeeRole = "Employee";
    private const string AdministratorRole = "Administrator";
    private const string ManagerRole = "Manager";
    private const string EmployeeCodeClaim = "employee_code";

    public async Task<bool> IsEmployeeOnlyAsync()
    {
        var user = await GetUserAsync();
        if (user.Identity?.IsAuthenticated != true)
            return false;

        return user.IsInRole(EmployeeRole)
               && !user.IsInRole(AdministratorRole)
               && !user.IsInRole(ManagerRole);
    }

    public async Task<string> GetEmployeeDisplayNameAsync()
    {
        var user = await GetUserAsync();
        var firstName = FindClaim(user, "given_name", ClaimTypes.GivenName);
        var lastName = FindClaim(user, "family_name", ClaimTypes.Surname);
        var middleName = FindClaim(user, "middle_name");

        var parts = new[] { firstName, lastName, middleName }
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToArray();

        return parts.Length > 0
            ? string.Join(" ", parts)
            : user.Identity?.Name ?? string.Empty;
    }

    public async Task<string?> GetEmployeeCodeAsync()
    {
        var user = await GetUserAsync();
        return FindClaim(user, EmployeeCodeClaim);
    }

    private async Task<ClaimsPrincipal> GetUserAsync()
    {
        var state = await authStateProvider.GetAuthenticationStateAsync();
        return state.User;
    }

    private static string? FindClaim(ClaimsPrincipal user, params string[] claimTypes)
    {
        foreach (var type in claimTypes)
        {
            var value = user.FindFirst(type)?.Value;
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }
        return null;
    }
}
