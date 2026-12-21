using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Mediator;
using Motivation.Application.Mappings;
using Motivation.Contracts.Dto;
using Motivation.Domain.Entities;
using Motivation.Domain.ValueObjects;

namespace Motivation.HRService.Application.Messaging.PositionMessages;

public class PostPosition
{
    public record Request(PositionCreateDto Model) : IRequest<Operation<PositionDto, string>>;

    public class Handler(IUnitOfWork unitOfWork)
        : IRequestHandler<Request, Operation<PositionDto, string>>
    {
        public async ValueTask<Operation<PositionDto, string>> Handle(Request positionRequest, CancellationToken cancellationToken)
        {
            var positionResult = BuildPosition(positionRequest.Model);
            if (!positionResult.Ok)
                return Operation.Error(positionResult.Error);

            await unitOfWork.GetRepository<Position>().InsertAsync(positionResult.Result, cancellationToken);
            await unitOfWork.SaveChangesAsync();
            if (unitOfWork.Result.Exception is not null)
                return Operation.Error(unitOfWork.Result.Exception.Message);

            return positionResult.Result.MapToDto();
        }

        private static Operation<Position, string> BuildPosition(PositionCreateDto model)
        {
            var codeResult = CodeValue.Create(model.Code ?? Guid.CreateVersion7().ToString());
            if (!codeResult.Ok)
                return Operation.Error(codeResult.Error);

            var titleResult = TitleValue.Create(model.Title);
            if (!titleResult.Ok)
                return Operation.Error(titleResult.Error);

            var baseSalaryResult = SalaryValue.Create(model.BaseSalary);
            if (!baseSalaryResult.Ok)
                return Operation.Error(baseSalaryResult.Error);

            var motivationPartResult = BuildMotivationPart(model.MotivationPart, model.RecalculateToHours);
            if (!motivationPartResult.Ok)
                return Operation.Error(motivationPartResult.Error);

            var workWeekType = WorkWeekTypeMapper.FromRussianString(model.WorkWeekType);
            if (!workWeekType)
                return Operation.Error("Work week type not found!");

            return Position.Create(
                titleResult.Result,
                codeResult.Result,
                baseSalaryResult.Result,
                workWeekType.Result,
                motivationPartResult.Result);
        }

        private static Operation<MotivationPart, string> BuildMotivationPart(
            decimal motivationPartValue,
            bool recalculateToHours)
        {
            var valueResult = MotivationPartValue.Create(motivationPartValue);
            if (!valueResult.Ok)
                return Operation.Error(valueResult.Error);

            return MotivationPart.Create(valueResult.Result, recalculateToHours);
        }
    }
}
