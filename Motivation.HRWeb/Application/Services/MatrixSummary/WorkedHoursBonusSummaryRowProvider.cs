using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Провайдер расчёта итоговой строки «Премия согласно отработанному времени».
/// </summary>
public sealed class WorkedHoursBonusSummaryRowProvider : IMatrixSummaryRowProvider
{
    private const string RowTitle = "Премия согласно отработанному времени";

    public int Order => 2;

    public MatrixSummaryRowModel? Calculate(MatrixSummaryContext context, MatrixSummaryMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(context);

        return new MatrixSummaryRowModel(
            Title: RowTitle,
            BonusValue: metrics.WorkedHoursBonus,
            Placement: MatrixSummaryRowPlacement.BeforePieceRate,
            Style: MatrixSummaryRowStyle.LightGrayPeach);
    }
}
