using Microsoft.AspNetCore.Components.Routing;

namespace Motivation.HRWeb.Components.Layout.Models;

/// <summary>
/// Неизменяемая модель пункта левого навигационного меню.
/// </summary>
public sealed record NavMenuItem(
    string Title,
    string Href,
    string IconClass,
    NavLinkMatch Match = NavLinkMatch.Prefix);
