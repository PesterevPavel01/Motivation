using Calabonga.OperationResults;
using Mediator;
using Motivation.Contracts.Dto;
using Motivation.HRWeb.Application.Clients;

namespace Motivation.HRWeb.Application.Messages.EmployeeMessages;

/// <summary>
/// Запрос на получение данных текущего сотрудника (по клайму employee_code).
/// </summary>
public static class GetCurrentEmployee
{
    public sealed record Request : IRequest<Operation<EmployeeDto?, string>>;

    public sealed class Handler(EmployeeApiClient apiClient)
        : IRequestHandler<Request, Operation<EmployeeDto?, string>>
    {
        public async ValueTask<Operation<EmployeeDto?, string>> Handle(
            Request request,
            CancellationToken cancellationToken)
            => await apiClient.GetCurrentAsync(cancellationToken);
    }
}
