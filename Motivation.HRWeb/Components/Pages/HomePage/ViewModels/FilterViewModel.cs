using Microsoft.AspNetCore.Components;
using Motivation.HRWeb.Application.Services;
using Motivation.HRWeb.Exceptions;
using Motivation.HRWeb.Components.Pages.HomePage.Models;

namespace Motivation.HRWeb.Components.Pages.HomePage.ViewModels;

public partial class FilterViewModel : IDisposable
{
    private readonly IMatrixEmployeeProvider _employeeProvider;
    private readonly NavigationManager _navigationManager;
    private readonly ICurrentUserContext _currentUserContext;

    public FilterViewModel(
        IMatrixEmployeeProvider employeeProvider,
        NavigationManager navigationManager,
        ICurrentUserContext currentUserContext)
    {
        _employeeProvider = employeeProvider;
        _navigationManager = navigationManager;
        _currentUserContext = currentUserContext;
    }

    public FilterModel Filter { get; set; } = new();
    public bool IsEmployeeLocked { get; private set; }
    public string LockedEmployeeDisplayName { get; private set; } = string.Empty;
    public bool IsLoading { get; set; }
    public string? ErrorMessage { get; set; }

    public event Action? OnStateChanged;
    public event Action? OnPositionsUpdated;
    public event Action? OnFilterApplied;

    public async Task LoadEmployeesAsync()
    {
        if (IsLoading || Filter.Employees?.Any() == true)
            return;

        IsLoading = true;
        NotifyStateChanged();

        try
        {
            ErrorMessage = null;
            IsEmployeeLocked = await _currentUserContext.IsEmployeeOnlyAsync();
            if (IsEmployeeLocked)
                LockedEmployeeDisplayName = await _currentUserContext.GetEmployeeDisplayNameAsync();

            var result = await _employeeProvider.GetAvailableEmployeesAsync();
            if (!result.Ok || result.Result is null)
            {
                ErrorMessage = result.Error ?? "Не удалось загрузить данные сотрудника";
                return;
            }

            Filter.Employees = result.Result.ToList();
            if (IsEmployeeLocked && Filter.Employees.FirstOrDefault() is { } currentEmployee)
            {
                Filter.EmployeeCode = currentEmployee.Code;
                OnEmployeeChanged();
                Filter.PositionCode = Filter.Positions?.FirstOrDefault()?.Code;
            }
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

    public void OnEmployeeChanged()
    {
        Filter.Positions = new List<PositionItem>();
        Filter.PositionCode = null;

        if (string.IsNullOrEmpty(Filter.EmployeeCode))
        {
            OnPositionsUpdated?.Invoke();
            NotifyStateChanged();
            return;
        }

        var employee = Filter.Employees?.FirstOrDefault(e => e.Code == Filter.EmployeeCode);
        if (employee == null)
        {
            OnPositionsUpdated?.Invoke();
            NotifyStateChanged();
            return;
        }

        Filter.Positions = employee.Positions?
            .Where(p => p.Position != null)
            .Select(p => new PositionItem
            {
                Code = p.Position!.Code ?? string.Empty,
                Title = p.Position!.Title ?? "Неизвестно"
            })
            .DistinctBy(p => p.Code)
            .ToList() ?? [];

        Filter.PositionCode = Filter.Positions.FirstOrDefault()?.Code;

        OnPositionsUpdated?.Invoke();
        NotifyStateChanged();
    }

    public void ApplyFilter()
    {
        OnFilterApplied?.Invoke();
    }

    private void NotifyStateChanged() => OnStateChanged?.Invoke();

    public void Dispose() { }
}