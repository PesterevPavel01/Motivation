using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Оркестрирует зарегистрированные провайдеры итоговых строк матрицы в порядке <see cref="IMatrixSummaryRowProvider.Order"/>.
/// </summary>
public sealed class MatrixSummaryBuilder : IMatrixSummaryBuilder
{
    private readonly IMatrixSummaryMetricsCalculator _metricsCalculator;
    private readonly IMatrixSummaryRowProvider[] _providers;

    public MatrixSummaryBuilder(
        IMatrixSummaryMetricsCalculator metricsCalculator,
        IEnumerable<IMatrixSummaryRowProvider> providers)
    {
        _metricsCalculator = metricsCalculator;
        _providers = providers.OrderBy(provider => provider.Order).ToArray();
    }

    public MatrixSummaryResult Build(MatrixSummaryContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var metrics = _metricsCalculator.Calculate(context);
        var beforePieceRate = new List<MatrixSummaryRowModel>();
        var bottom = new List<MatrixSummaryRowModel>();

        foreach (var provider in _providers)
        {
            var row = provider.Calculate(context, metrics);
            if (row is null)
                continue;

            if (row.Placement == MatrixSummaryRowPlacement.BeforePieceRate)
                beforePieceRate.Add(row);
            else
                bottom.Add(row);
        }

        return new MatrixSummaryResult(beforePieceRate, bottom);
    }
}
