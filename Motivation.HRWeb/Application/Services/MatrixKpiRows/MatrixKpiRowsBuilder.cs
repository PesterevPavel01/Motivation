using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Mappings;
using Motivation.HRWeb.Application.Services.MatrixIndicators;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixKpiRows;

/// <inheritdoc />
public sealed class MatrixKpiRowsBuilder(IMatrixIndicatorPolicy indicatorPolicy)
    : IMatrixKpiRowsBuilder
{
    public MatrixKpiRowsResult Build(EmployeePositionDto position, int month, int year)
    {
        ArgumentNullException.ThrowIfNull(position);

        var motivationPart = position.Position?.MotivationPart ?? 0m;
        var kpis = position.Position?.Kpis ?? [];
        var allRows = kpis
            .ToKpiRowModels(month, year, motivationPart, indicatorPolicy.EvaluateAchievement)
            .ToList();

        var nonPieceRateRows = allRows.Where(row => !row.IsPieceRate).ToList();
        var pieceRateRows = allRows.Where(row => row.IsPieceRate).ToList();

        return new MatrixKpiRowsResult(allRows, nonPieceRateRows, pieceRateRows);
    }
}
