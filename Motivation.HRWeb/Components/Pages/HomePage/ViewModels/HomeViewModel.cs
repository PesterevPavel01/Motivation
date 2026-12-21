using Microsoft.AspNetCore.Components;
using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Services;
using Motivation.HRWeb.Application.Services.MatrixCards;
using Motivation.HRWeb.Application.Services.MatrixKpiRows;
using Motivation.HRWeb.Application.Services.MatrixSummary;
using Motivation.HRWeb.Components.Pages.HomePage.Models;
using Motivation.HRWeb.Exceptions;

namespace Motivation.HRWeb.Components.Pages.HomePage.ViewModels;

public class HomeViewModel(
    NavigationManager navigationManager,
    IMatrixSummaryBuilder summaryBuilder,
    IMatrixEmployeeProvider employeeProvider,
    IMatrixCardsBuilder cardsBuilder,
    IMatrixKpiRowsBuilder kpiRowsBuilder)
    : IDisposable
{
    private MatrixSummaryContext? _currentContext;

    public List<HomeModel> LeftTableData { get; set; } = [];
    public List<KpiRowModel> KpiTableData { get; set; } = [];
    public IReadOnlyList<KpiRowModel> NonPieceRateKpiRows { get; private set; } = [];
    public IReadOnlyList<KpiRowModel> PieceRateKpiRows { get; private set; } = [];
    public MatrixSummaryResult Summary { get; private set; } = MatrixSummaryResult.Empty;
    public bool IsLoading { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public event Action? OnStateChanged;

    public async Task LoadDataAsync(string employeeCode, string positionCode, int month, int year)
    {
        ResetBeforeLoad();
        if (string.IsNullOrEmpty(employeeCode))
        {
            ErrorMessage = "Выберите сотрудника";
            NotifyStateChanged();
            return;
        }

        if (year is < 2020 or > 2100 || month is < 1 or > 12)
        {
            ErrorMessage = "Укажите корректный год (2020–2100) и месяц (1–12)";
            NotifyStateChanged();
            return;
        }

        IsLoading = true;
        NotifyStateChanged();
        try { await LoadMatrixAsync(employeeCode, positionCode, month, year); }
        catch (RedirectToLoginException) { navigationManager.NavigateTo("/authentication/login", forceLoad: true); }
        catch (Exception ex) { ErrorMessage = ex.Message; }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    public Task EditFactCellCompleted(EditableFactCellSaveResult result)
    {
        if (result.Success)
        {
            result.Row.Fact = result.NewValue;
            if (_currentContext is not null)
            {
                _currentContext = _currentContext with { KpiRows = KpiTableData.AsReadOnly() };
                Summary = summaryBuilder.Build(_currentContext);
            }
        }
        else
        {
            ErrorMessage = result.ErrorMessage;
        }

        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public void ClearMessages()
    {
        ErrorMessage = null;
        SuccessMessage = null;
        NotifyStateChanged();
    }

    public void NotifyStateChanged() => OnStateChanged?.Invoke();

    public void Dispose() { }

    private void ResetBeforeLoad()
    {
        LeftTableData = [];
        KpiTableData = [];
        NonPieceRateKpiRows = [];
        PieceRateKpiRows = [];
        Summary = MatrixSummaryResult.Empty;
        _currentContext = null;
        ErrorMessage = null;
    }

    private async Task LoadMatrixAsync(string employeeCode, string positionCode, int month, int year)
    {
        var employeeResult = await employeeProvider.GetEmployeeForMatrixAsync(employeeCode);
        if (!employeeResult.Ok || employeeResult.Result is null)
        {
            ErrorMessage = employeeResult.Error ?? "Не удалось загрузить данные сотрудника";
            return;
        }

        var employee = employeeResult.Result;
        if (string.IsNullOrEmpty(positionCode))
        {
            ErrorMessage = "Выберите должность";
            return;
        }

        var position = employee.Positions?.FirstOrDefault(p => p.Position?.Code == positionCode);
        if (position is null)
        {
            ErrorMessage = "Должность не найдена";
            return;
        }

        var cardsResult = await cardsBuilder.BuildAsync(position, month, year);
        var kpiRowsResult = kpiRowsBuilder.Build(position, month, year);
        ApplyMatrixState(employee, position, month, year, cardsResult, kpiRowsResult);
    }

    private void ApplyMatrixState(
        EmployeeDto employee,
        EmployeePositionDto position,
        int month,
        int year,
        MatrixCardsBuildResult cardsResult,
        MatrixKpiRowsResult kpiRowsResult)
    {
        LeftTableData = cardsResult.Cards.ToList();
        KpiTableData = kpiRowsResult.AllRows.ToList();
        NonPieceRateKpiRows = kpiRowsResult.NonPieceRateRows;
        PieceRateKpiRows = kpiRowsResult.PieceRateRows;

        _currentContext = new MatrixSummaryContext(
            employee, position, month, year, KpiTableData.AsReadOnly(),
            cardsResult.StandardHours, cardsResult.ActualHours, cardsResult.ExtraPart, cardsResult.Salary);
        Summary = summaryBuilder.Build(_currentContext);
    }
}