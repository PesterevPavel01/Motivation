using Mediator;
using Microsoft.AspNetCore.Components;
using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Clients.Models;
using Motivation.HRWeb.Application.Messages.AccountMessages;
using Motivation.HRWeb.Application.Messages.EmployeeMessages;
using Motivation.HRWeb.Components.Pages.RegisterPage.Models;
using Motivation.HRWeb.Exceptions;

namespace Motivation.HRWeb.Components.Pages.RegisterPage.ViewModels;

/// <summary>
/// ViewModel страницы регистрации пользователей с ролью Employee.
/// </summary>
public sealed class RegisterUserViewModel(IMediator mediator, NavigationManager navigationManager)
{
    public RegisterUserModel Model { get; } = new();
    public List<EmployeeDto> Employees { get; private set; } = [];
    public bool IsLoading { get; private set; }
    public bool IsSubmitting { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? SuccessMessage { get; private set; }

    public async Task LoadEmployeesAsync()
    {
        if (IsLoading || Employees.Count > 0)
            return;

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var result = await mediator.Send(new GetAllEmployees.Request());
            if (result.Ok && result.Result is not null)
                Employees = result.Result.OrderBy(e => e.FullName).ToList();
            else if (!result.Ok)
                ErrorMessage = result.Error;
        }
        catch (RedirectToLoginException)
        {
            navigationManager.NavigateTo("/authentication/login", forceLoad: true);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void OnEmployeeSelected(string? employeeCode)
    {
        Model.EmployeeCode = employeeCode ?? string.Empty;
        var employee = Employees.FirstOrDefault(e => e.Code == employeeCode);
        if (employee is null)
            return;

        Model.FirstName = employee.FirstName;
        Model.LastName = employee.LastName;
        Model.SecondName = employee.SecondName;
    }

    public async Task SubmitAsync()
    {
        IsSubmitting = true;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var dto = BuildRequestDto();
            var result = await mediator.Send(new RegisterEmployeeUser.Request(dto));
            if (!result.Ok)
            {
                ErrorMessage = result.Error ?? "Не удалось зарегистрировать пользователя.";
                return;
            }

            SuccessMessage = $"Пользователь {dto.UserName} ({dto.FirstName} {dto.LastName}) успешно создан с ролью Employee.";
            Model.Reset();
        }
        catch (RedirectToLoginException)
        {
            navigationManager.NavigateTo("/authentication/login", forceLoad: true);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    private RegisterUserRequestDto BuildRequestDto() => new(
        UserName: Model.UserName.Trim(),
        FirstName: Model.FirstName.Trim(),
        SecondName: string.IsNullOrWhiteSpace(Model.SecondName) ? null : Model.SecondName.Trim(),
        LastName: Model.LastName.Trim(),
        EmployeeCode: Model.EmployeeCode.Trim(),
        Password: Model.Password,
        ConfirmPassword: Model.ConfirmPassword);
}
