using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Services.MatrixIndicators;
using Motivation.HRWeb.Application.Services.MatrixSummary;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Tests;

public sealed class MatrixSummaryMetricsCalculatorTests
{
    private const int TestMonth = 4;
    private const int TestYear = 2026;

    [Fact]
    public void Total_salary_includes_extra_part_when_present()
    {
        var sut = CreateCalculator();
        var context = CreateContext(
            calculatedSalary: 50000m,
            extraPart: 12000m);

        var result = sut.Calculate(context);

        Assert.Equal(62000m, result.TotalSalary);
    }

    [Fact]
    public void Total_salary_handles_missing_extra_part()
    {
        var sut = CreateCalculator();
        var context = CreateContext(
            calculatedSalary: 50000m,
            extraPart: null);

        var result = sut.Calculate(context);

        Assert.Equal(50000m, result.TotalSalary);
    }

    [Fact]
    public void Total_salary_subtracts_deductions_for_matching_period_and_ignores_other_periods()
    {
        var sut = CreateCalculator();
        var deductions = new DeductionDto?[]
        {
            new("D1", "Штраф 1", "P1", 3000m, TestMonth, TestYear),
            new("D2", "Штраф 2", "P1", 2000m, TestMonth, TestYear),
            new("D3", "Другой месяц", "P1", 7000m, 3, TestYear),
            new("D4", "Другой год", "P1", 9000m, TestMonth, 2025),
            null
        };
        var context = CreateContext(
            calculatedSalary: 50000m,
            extraPart: null,
            deductions: deductions);

        var result = sut.Calculate(context);

        Assert.Equal(5000m, result.DeductionSum);
        Assert.Equal(45000m, result.TotalSalary);
    }

    [Fact]
    public void Total_salary_combines_salary_extra_part_bonuses_and_deductions()
    {
        var sut = CreateCalculator();
        var kpiRows = new KpiRowModel[]
        {
            new PlannedKpiRowModel { Bonus = 8000m, MotivationPart = 10000m },
            new ProgressiveKpiRowModel { Bonus = 4000m }
        };
        var deductions = new DeductionDto?[]
        {
            new("D1", "Удержание текущего периода", "P1", 3000m, TestMonth, TestYear),
            new("D2", "Удержание другого периода", "P1", 999m, 5, TestYear)
        };
        var context = CreateContext(
            calculatedSalary: 50000m,
            extraPart: 10000m,
            kpiRows: kpiRows,
            standardHours: 160m,
            actualHours: 120m,
            deductions: deductions);

        var result = sut.Calculate(context);

        Assert.Equal(10000m, result.NonPieceRateMotivationSum);
        Assert.Equal(8000m, result.NonPieceRateBonusSum);
        Assert.Equal(4000m, result.PieceRateBonusSum);
        Assert.Equal(8000m, result.WorkedHoursBonus);
        Assert.Equal(3000m, result.DeductionSum);
        Assert.Equal(69000m, result.TotalSalary);
    }

    private static MatrixSummaryMetricsCalculator CreateCalculator()
        => new(new MatrixIndicatorPolicy());

    private static MatrixSummaryContext CreateContext(
        decimal calculatedSalary,
        decimal? extraPart,
        IReadOnlyList<KpiRowModel>? kpiRows = null,
        decimal? standardHours = null,
        decimal? actualHours = null,
        IEnumerable<DeductionDto?>? deductions = null)
    {
        var employee = new EmployeeDto
        {
            Code = "E1",
            FirstName = "Иван",
            SecondName = "Иванович",
            LastName = "Иванов",
            FullName = "Иванов Иван Иванович"
        };
        var position = new EmployeePositionDto
        {
            DeductionHistory = deductions ?? []
        };

        return new MatrixSummaryContext(
            Employee: employee,
            Position: position,
            Month: TestMonth,
            Year: TestYear,
            KpiRows: kpiRows ?? [],
            StandardHours: standardHours,
            ActualHours: actualHours,
            ExtraPart: extraPart,
            CalculatedSalary: calculatedSalary);
    }
}
