using FluentValidation;
using Motivation.IdentityServer.Web.Application.Messaging.ProfileMessages.Queries;

namespace Motivation.IdentityServer.Web.Application.Messaging.ProfileMessages;

/// <summary>
/// Серверный валидатор запроса регистрации пользователя с ролью Employee.
/// </summary>
public sealed class RegisterAccountValidator : AbstractValidator<RegisterAccount.Request>
{
    public RegisterAccountValidator()
    {
        RuleFor(x => x.Model).NotNull();

        When(x => x.Model is not null, ConfigureModelRules);
    }

    private void ConfigureModelRules()
    {
        RuleFor(x => x.Model.EmployeeCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Model.UserName).NotEmpty().Length(2, 50);
        RuleFor(x => x.Model.FirstName).NotEmpty().Length(2, 50);
        RuleFor(x => x.Model.LastName).NotEmpty().Length(2, 50);
        RuleFor(x => x.Model.SecondName).MaximumLength(50);
        RuleFor(x => x.Model.Password).NotEmpty().Length(8, 100);
        RuleFor(x => x.Model.ConfirmPassword)
            .Equal(x => x.Model.Password)
            .WithMessage("Пароли не совпадают.");
    }
}
