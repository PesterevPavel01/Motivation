using Mediator;
using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Messages.TimeStandardHours;
using Motivation.HRWeb.Application.Services.MatrixIndicators;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Application.Services.MatrixCards;

/// <inheritdoc />
public sealed class MatrixCardsBuilder(
    IMediator mediator,
    IMatrixIndicatorPolicy indicatorPolicy)
    : IMatrixCardsBuilder
{
    public async Task<MatrixCardsBuildResult> BuildAsync(
        EmployeePositionDto position,
        int month,
        int year,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(position);

        var standardHours = await GetStandardHoursAsync(position, month, year, cancellationToken);
        var actualHours = GetActualHours(position.ActualHoursHistory, month, year);
        var extraPart = GetExtraPart(position.ExtraPartHistory, month, year);
        var baseSalary = position.Position?.BaseSalary ?? 0m;
        var motivationPart = position.Position?.MotivationPart ?? 0m;
        var salary = CalculateSalary(baseSalary, actualHours, standardHours);

        var cards = CreateCards(standardHours, actualHours, baseSalary, extraPart, salary, motivationPart);
        return new MatrixCardsBuildResult(cards, standardHours, actualHours, extraPart, salary);
    }

    private IReadOnlyList<HomeModel> CreateCards(
        decimal? standardHours,
        decimal? actualHours,
        decimal baseSalary,
        decimal? extraPart,
        decimal salary,
        decimal motivationPart)
    {
        var workedHoursStatus = indicatorPolicy.EvaluateWorkedHours(actualHours, standardHours);

        return
        [
            new() { Parameter = "Норма часов", Value = ValueFormatter.FormatValue(standardHours) },
            new() { Parameter = "Отработано часов", Value = ValueFormatter.FormatValue(actualHours), Status = workedHoursStatus },
            new() { Parameter = "Оклад", Value = ValueFormatter.FormatValue(baseSalary) },
            new() { Parameter = "Надбавка", Value = ValueFormatter.FormatValue(extraPart) },
            new() { Parameter = "Итого по окладу", Value = ValueFormatter.FormatValue(salary), Status = MatrixIndicatorStatus.Success },
            new() { Parameter = "Премия", Value = ValueFormatter.FormatValue(motivationPart) }
        ];
    }

    private async Task<decimal?> GetStandardHoursAsync(
        EmployeePositionDto position,
        int month,
        int year,
        CancellationToken cancellationToken)
    {
        var workWeekType = position.Position?.WorkWeekType;
        if (string.IsNullOrEmpty(workWeekType))
            return null;

        var result = await mediator.Send(new GetStandardHours.Request(month, year, workWeekType), cancellationToken);
        return result.Ok ? result.Result?.Value : null;
    }

    private static decimal? GetActualHours(IEnumerable<ActualHoursDto?>? hours, int month, int year)
        => hours?.FirstOrDefault(h => h is not null && h.Month == month && h.Year == year)?.Value;

    private static decimal? GetExtraPart(IEnumerable<ExtraPartDto?>? extraParts, int month, int year)
    {
        var date = new DateTime(year, month, 1);
        return extraParts?.FirstOrDefault(e => e is not null && e.ValidFrom <= date && e.ValidTo >= date)?.Value;
    }

    private static decimal CalculateSalary(decimal baseSalary, decimal? actualHours, decimal? standardHours)
    {
        if (standardHours is not > 0m || actualHours is null)
            return 0m;

        return baseSalary / standardHours.Value * actualHours.Value;
    }
}
