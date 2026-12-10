using System.ComponentModel.DataAnnotations;

namespace Motivation.HRWeb.Components.Pages.RegisterPage.Models;

/// <summary>
/// Модель формы регистрации нового пользователя с ролью Employee.
/// </summary>
public sealed class RegisterUserModel
{
    [Required(ErrorMessage = "Выберите сотрудника из справочника")]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите логин")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Логин должен содержать от 2 до 50 символов")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите имя")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Отчество не должно превышать 50 символов")]
    public string? SecondName { get; set; }

    [Required(ErrorMessage = "Укажите фамилию")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите пароль")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль должен содержать минимум 8 символов")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Подтвердите пароль")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public void Reset()
    {
        EmployeeCode = string.Empty;
        UserName = string.Empty;
        FirstName = string.Empty;
        SecondName = null;
        LastName = string.Empty;
        Password = string.Empty;
        ConfirmPassword = string.Empty;
    }
}
