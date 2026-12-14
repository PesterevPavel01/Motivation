using Motivation.HRWeb.Application.Services.MatrixIndicators;

namespace Motivation.HRWeb.Components.Pages.HomePage.Models;

public class HomeModel
{
    public required string Parameter { get; set; }
    public required string Value { get; set; }
    public MatrixIndicatorStatus Status { get; init; } = MatrixIndicatorStatus.Neutral;
}
