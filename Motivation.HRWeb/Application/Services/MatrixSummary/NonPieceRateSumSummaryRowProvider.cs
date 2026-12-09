using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Провайдер расчёта итоговой строки «СУММА» по несдельным показателям.
/// </summary>
public sealed class NonPieceRateSumSummaryRowProvider : IMatrixSummaryRowProvider
{
    private const string RowTitle = "СУММА";

    public int Order => 1;

    public MatrixSummaryRowModel? Calculate(MatrixSummaryContext context, MatrixSummaryMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(context);

        return new MatrixSummaryRowModel(
            Title: RowTitle,
            BonusValue: metrics.NonPieceRateBonusSum,
            MotivationPartValue: metrics.NonPieceRateMotivationSum,
            Placement: MatrixSummaryRowPlacement.BeforePieceRate,
            Style: MatrixSummaryRowStyle.LightGray);
    }
}
