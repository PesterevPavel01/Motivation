using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Провайдер расчёта итоговой строки «Сумма штрафа» по выбранной должности за выбранный период.
/// </summary>
public sealed class DeductionSummaryRowProvider : IMatrixSummaryRowProvider
{
    private const string RowTitle = "Сумма штрафа";

    public int Order => 10;

    public MatrixSummaryRowModel? Calculate(MatrixSummaryContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var totalDeduction = context.Position.DeductionHistory?
            .Where(d => d is not null && d.Month == context.Month && d.Year == context.Year)
            .Sum(d => d!.Value) ?? 0m;

        return new MatrixSummaryRowModel(RowTitle, totalDeduction);
    }
}
