using Mediator;
using Microsoft.AspNetCore.Components;
using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application;
using Motivation.HRWeb.Application.Mappings;
using Motivation.HRWeb.Application.Messages.EmployeeMessages;
using Motivation.HRWeb.Application.Messages.TimeStandardHours;
using Motivation.HRWeb.Application.Services;
using Motivation.HRWeb.Application.Services.MatrixSummary;
using Motivation.HRWeb.Components.Pages.HomePage.Helpers;
using Motivation.HRWeb.Components.Pages.HomePage.Models;
using Motivation.HRWeb.Exceptions;

namespace Motivation.HRWeb.Components.Pages.HomePage.ViewModels;

public class HomeViewModel : IDisposable
{
    private readonly IMediator _mediator;
    private readonly NavigationManager _navigationManager;
    private readonly IMatrixSummaryBuilder _summaryBuilder;
    private readonly IMatrixEmployeeProvider _employeeProvider;
    private MatrixSummaryContext? _currentContext;

    public HomeViewModel(
        IMediator mediator,
        NavigationManager navigationManager,
        IMatrixSummaryBuilder summaryBuilder,
        IMatrixEmployeeProvider employeeProvider)
    {
        _mediator = mediator;
        _navigationManager = navigationManager;
        _summaryBuilder = summaryBuilder;
        _employeeProvider = employeeProvider;
    }

    public List<HomeModel> LeftTableData { get; set; } = [];
    public List<KpiRowModel> KpiTableData { get; set; } = [];
    public IReadOnlyList<KpiRowModel> NonPieceRateKpiRows { get; private set; } = [];
    public IReadOnlyList<KpiRowModel> PieceRateKpiRows { get; private set; } = [];
    public MatrixSummaryResult Summary { get; private set; } = MatrixSummaryResult.Empty;
    public bool IsLoading { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public event Action? OnStateChanged;

    public async Task LoadDataAsync(
        string employeeCode,
        string positionCode,
        int month,
        int year)
    {
        Summary = MatrixSummaryResult.Empty;
        _currentContext = null;

        if (string.IsNullOrEmpty(employeeCode))
        {
            ErrorMessage = "Выберите сотрудника";
            NotifyStateChanged();
            return;
        }

        IsLoading = true;
        ErrorMessage = null;
        NotifyStateChanged();

        try
        {
            var employeeResult = await _employeeProvider.GetEmployeeForMatrixAsync(employeeCode);
            if (!employeeResult.Ok || employeeResult.Result is null)
            {
                ErrorMessage = employeeResult.Error ?? "Не удалось загрузить данные сотрудника";
                return;
            }

            var employee = employeeResult.Result;

            var position = employee.Positions?.FirstOrDefault(p => p.Position?.Code == positionCode);
            if (position == null)
            {
                ErrorMessage = "Должность не найдена";
                return;
            }

            var leftMetrics = await BuildLeftTableAsync(employee, position, month, year);
            await BuildKpiTableAsync(employee, position, month, year);

            _currentContext = new MatrixSummaryContext(
                employee,
                position,
                month,
                year,
                KpiTableData.AsReadOnly(),
                leftMetrics.StandardHours,
                leftMetrics.ActualHours,
                leftMetrics.ExtraPart,
                leftMetrics.Salary);
            Summary = _summaryBuilder.Build(_currentContext);

            NotifyStateChanged();
        }
        catch (RedirectToLoginException)
        {
            _navigationManager.NavigateTo("/authentication/login", forceLoad: true);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    public async Task EditFactCellCompleted(EditableFactCellSaveResult result)
    {
        if (result.Success)
        {
            result.Row.Fact = result.NewValue;
            if (_currentContext is not null)
            {
                _currentContext = _currentContext with { KpiRows = KpiTableData.AsReadOnly() };
                Summary = _summaryBuilder.Build(_currentContext);
            }
        }
        else
        {
            ErrorMessage = result.ErrorMessage;
        }
        NotifyStateChanged();
        await Task.CompletedTask;
    }

    public void ClearMessages()
    {
        ErrorMessage = null;
        SuccessMessage = null;
        NotifyStateChanged();
    }

    private async Task<(decimal? StandardHours, decimal? ActualHours, decimal? ExtraPart, decimal Salary)> BuildLeftTableAsync(
        EmployeeDto employee, EmployeePositionDto position, int month, int year)
    {
        var standardHours = await GetStandardHoursAsync(position, month, year);
        var actualHours = HomeHelper.GetActualHours(position?.ActualHoursHistory!, month, year);
        var extraPart = HomeHelper.GetExtraPart(position?.ExtraPartHistory!, month, year);
        var baseSalary = position?.Position?.BaseSalary ?? 0;
        var motivationPart = position?.Position?.MotivationPart ?? 0;
        var salary = HomeHelper.CalculateSalary(baseSalary, actualHours, standardHours);

        LeftTableData = new List<HomeModel>
        {
            new() { Parameter = "Норма часов", Value = ValueFormatter.FormatValue(standardHours) },
            new() { Parameter = "Отработано часов", Value = ValueFormatter.FormatValue(actualHours) },
            new() { Parameter = "Оклад", Value = ValueFormatter.FormatValue(baseSalary) },
            new() { Parameter = "Надбавка", Value = ValueFormatter.FormatValue(extraPart) },
            new() { Parameter = "Итого по окладу", Value = ValueFormatter.FormatValue(salary) },
            new() { Parameter = "Премия", Value = ValueFormatter.FormatValue(motivationPart) }
        };

        return (standardHours, actualHours, extraPart, salary);
    }

    private async Task BuildKpiTableAsync(EmployeeDto employee, EmployeePositionDto position, int month, int year)
    {
        var motivationPart = position.Position?.MotivationPart ?? 0;
        var kpis = position.Position?.Kpis ?? [];

        KpiTableData = kpis
            .ToKpiRowModels(position, month, year, motivationPart)
            .ToList();
        NonPieceRateKpiRows = KpiTableData.Where(row => !row.IsPieceRate).ToList();
        PieceRateKpiRows = KpiTableData.Where(row => row.IsPieceRate).ToList();

        await Task.CompletedTask;
    }

    private async Task<decimal?> GetStandardHoursAsync(EmployeePositionDto position, int month, int year)
    {
        var workWeekType = position.Position?.WorkWeekType;
        if (string.IsNullOrEmpty(workWeekType)) return null;

        var result = await _mediator.Send(new GetStandardHours.Request(month, year, workWeekType));
        return result.Ok ? result.Result?.Value : null;
    }

    public void NotifyStateChanged() => OnStateChanged?.Invoke();

    public void Dispose() { }
}