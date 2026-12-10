using Calabonga.OperationResults;
using Motivation.Contracts.Dto;

namespace Motivation.HRWeb.Application.Services;

/// <summary>
/// Поставщик списка сотрудников для Матрицы с учётом роли текущего пользователя.
/// </summary>
public interface IMatrixEmployeeProvider
{
    Task<Operation<IReadOnlyList<EmployeeDto>, string>> GetAvailableEmployeesAsync(
        CancellationToken cancellationToken = default);

    Task<Operation<EmployeeDto, string>> GetEmployeeForMatrixAsync(
        string employeeCode,
        CancellationToken cancellationToken = default);
}
