using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Провайдер расчёта итоговой строки «ИТОГО ЗАРПЛАТА».
/// </summary>
public sealed class TotalSalarySummaryRowProvider : IMatrixSummaryRowProvider
{
    private const string RowTitle = "ИТОГО ЗАРПЛАТА";

    public int Order => 20;

    public MatrixSummaryRowModel? Calculate(MatrixSummaryContext context, MatrixSummaryMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(context);

        return new MatrixSummaryRowModel(
            Title: RowTitle,
            BonusValue: metrics.TotalSalary,
            Placement: MatrixSummaryRowPlacement.Bottom,
            Style: MatrixSummaryRowStyle.LightGrayGreen);
    }
}
