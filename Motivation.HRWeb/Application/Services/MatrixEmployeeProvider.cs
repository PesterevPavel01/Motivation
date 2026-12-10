using Calabonga.OperationResults;
using Mediator;
using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Messages.EmployeeMessages;

namespace Motivation.HRWeb.Application.Services;

/// <inheritdoc />
public sealed class MatrixEmployeeProvider(
    IMediator mediator,
    ICurrentUserContext currentUserContext)
    : IMatrixEmployeeProvider
{
    public async Task<Operation<IReadOnlyList<EmployeeDto>, string>> GetAvailableEmployeesAsync(
        CancellationToken cancellationToken = default)
    {
        if (await currentUserContext.IsEmployeeOnlyAsync())
        {
            var currentResult = await mediator.Send(new GetCurrentEmployee.Request(), cancellationToken);
            if (!currentResult.Ok || currentResult.Result is null)
                return Operation.Error(currentResult.Error ?? "Не удалось загрузить данные сотрудника");

            return Operation.Result<IReadOnlyList<EmployeeDto>>([currentResult.Result]);
        }

        var allResult = await mediator.Send(new GetAllEmployees.Request(), cancellationToken);
        if (!allResult.Ok || allResult.Result is null)
            return Operation.Error(allResult.Error ?? "Не удалось загрузить список сотрудников");

        return Operation.Result<IReadOnlyList<EmployeeDto>>(allResult.Result.ToList());
    }

    public async Task<Operation<EmployeeDto, string>> GetEmployeeForMatrixAsync(
        string employeeCode,
        CancellationToken cancellationToken = default)
    {
        var employeesResult = await GetAvailableEmployeesAsync(cancellationToken);
        if (!employeesResult.Ok)
            return Operation.Error(employeesResult.Error);

        var employee = await currentUserContext.IsEmployeeOnlyAsync()
            ? employeesResult.Result!.FirstOrDefault()
            : employeesResult.Result!.FirstOrDefault(e => e.Code == employeeCode);

        return employee is null
            ? Operation.Error("Сотрудник не найден")
            : Operation.Result(employee);
    }
}
