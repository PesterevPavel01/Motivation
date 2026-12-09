using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Провайдер расчёта итоговой строки «Сумма штрафа» по выбранной должности за выбранный период.
/// </summary>
public sealed class DeductionSummaryRowProvider : IMatrixSummaryRowProvider
{
    private const string RowTitle = "Сумма штрафа";

    public int Order => 10;

    public MatrixSummaryRowModel? Calculate(MatrixSummaryContext context, MatrixSummaryMetrics metrics)
    {
        ArgumentNullException.ThrowIfNull(context);

        return new MatrixSummaryRowModel(
            Title: RowTitle,
            BonusValue: metrics.DeductionSum,
            Placement: MatrixSummaryRowPlacement.Bottom,
            Style: MatrixSummaryRowStyle.LightGrayPink);
    }
}
