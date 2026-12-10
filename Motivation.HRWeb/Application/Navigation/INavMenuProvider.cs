using Motivation.HRWeb.Components.Layout.Models;

namespace Motivation.HRWeb.Application.Navigation;

/// <summary>
/// Поставщик конфигурации пунктов левого навигационного меню.
/// </summary>
public interface INavMenuProvider
{
    /// <summary>
    /// Публичные пункты меню, доступные без авторизации.
    /// </summary>
    IReadOnlyList<NavMenuItem> PublicItems { get; }

    /// <summary>
    /// Пункты меню, доступные только авторизованным пользователям (Administrator, Manager).
    /// </summary>
    IReadOnlyList<NavMenuItem> AuthorizedItems { get; }

    /// <summary>
    /// Пункты меню, доступные только администратору.
    /// </summary>
    IReadOnlyList<NavMenuItem> AdminItems { get; }
}
