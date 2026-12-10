using Microsoft.AspNetCore.Components.Routing;
using Motivation.HRWeb.Components.Layout.Models;

namespace Motivation.HRWeb.Application.Navigation;

/// <summary>
/// Единый источник конфигурации пунктов левого навигационного меню.
/// </summary>
public sealed class NavMenuProvider : INavMenuProvider
{
    public IReadOnlyList<NavMenuItem> PublicItems { get; } =
    [
        new("Матрица", "", "bi-house-door-fill", NavLinkMatch.All)
    ];

    public IReadOnlyList<NavMenuItem> AuthorizedItems { get; } =
    [
        new("Сотрудники", "employees", "bi-person"),
        new("Должности", "positions", "bi-briefcase"),
        new("Табель", "time-sheet", "bi-clock-history"),
        new("Премии и штрафы", "extra-part-and-deductions", "bi-wallet2"),
        new("KPI", "kpis", "bi-graph-up-arrow"),
        new("Цели", "targets", "bi-bullseye")
    ];

    public IReadOnlyList<NavMenuItem> AdminItems { get; } =
    [
        new("Регистрация", "register", "bi-person-plus")
    ];
}
