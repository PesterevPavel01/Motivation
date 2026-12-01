using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixSummary;

/// <summary>
/// Оркестрирует зарегистрированные провайдеры итоговых строк матрицы в порядке <see cref="IMatrixSummaryRowProvider.Order"/>.
/// </summary>
public sealed class MatrixSummaryBuilder : IMatrixSummaryBuilder
{
    private readonly IEnumerable<IMatrixSummaryRowProvider> _providers;

    public MatrixSummaryBuilder(IEnumerable<IMatrixSummaryRowProvider> providers)
    {
        _providers = providers;
    }

    public IReadOnlyList<MatrixSummaryRowModel> Build(MatrixSummaryContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return _providers
            .OrderBy(provider => provider.Order)
            .Select(provider => provider.Calculate(context))
            .Where(row => row is not null)
            .Cast<MatrixSummaryRowModel>()
            .ToList();
    }
}
