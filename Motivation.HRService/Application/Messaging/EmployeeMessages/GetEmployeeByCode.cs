using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Motivation.Application.Mappings;
using Motivation.Contracts.Dto;
using Motivation.Domain.Entities;
using Motivation.Domain.ValueObjects;

namespace Motivation.HRService.Application.Messaging.EmployeeMessages;

/// <summary>
/// Запрос на получение сотрудника по его коду с полной загрузкой данных для матрицы.
/// </summary>
public static class GetEmployeeByCode
{
    public record Request(string EmployeeCode) : IRequest<Operation<EmployeeDto, string>>;

    public class Handler(IUnitOfWork unitOfWork, ILogger<Handler> logger)
        : IRequestHandler<Request, Operation<EmployeeDto, string>>
    {
        public async ValueTask<Operation<EmployeeDto, string>> Handle(
            Request request,
            CancellationToken cancellationToken)
        {
            var codeResult = CodeValue.Create(request.EmployeeCode);
            if (!codeResult.Ok)
            {
                return Operation.Error("Некорректный код сотрудника.");
            }

            var employee = await unitOfWork.GetRepository<Employee>()
                .GetFirstOrDefaultAsync(
                    predicate: x => x.Enabled && x.Code == codeResult.Result,
                    include: IncludeEmployeeDetails);

            if (employee is null)
            {
                logger.LogWarning("Employee with code {EmployeeCode} was not found", request.EmployeeCode);
                return Operation.Error("Сотрудник не найден.");
            }

            return employee.MapToDto();
        }

        private static IIncludableQueryable<Employee, object> IncludeEmployeeDetails(IQueryable<Employee> query)
            => query
                .Include(x => x.TargetHistory)
                .Include(x => x.EmployeePositions)
                    .ThenInclude(x => x.Position)
                        .ThenInclude(x => x.PositionKpiHistory)
                            .ThenInclude(x => x.Kpi)
                                .ThenInclude(x => x.MeasurementUnit)
                .Include(x => x.EmployeePositions)
                    .ThenInclude(x => x.Position)
                        .ThenInclude(x => x.PositionKpiHistory)
                            .ThenInclude(x => x.TargetHistory)
                                .ThenInclude(x => x.Employee)
                .Include(x => x.EmployeePositions)
                    .ThenInclude(x => x.ActualHoursHistory)
                .Include(x => x.EmployeePositions)
                    .ThenInclude(x => x.ExtraPartHistory)
                .Include(x => x.EmployeePositions)
                    .ThenInclude(x => x.DeductionHistory);
    }
}
