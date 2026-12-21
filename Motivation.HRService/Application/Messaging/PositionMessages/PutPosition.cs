using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Mediator;
using Motivation.Application.Mappings;
using Motivation.Contracts.Dto;
using Motivation.Domain.Entities;
using Motivation.Domain.Enum;
using Motivation.Domain.ValueObjects;

namespace Motivation.HRService.Application.Messaging.PositionMessages;

public class PutPosition
{
    public record Request(string Code, PositionUpdateDto Model) : IRequest<Operation<bool, string>>;

    private sealed record ValidatedUpdate(
        CodeValue NewCode,
        TitleValue Title,
        SalaryValue BaseSalary,
        MotivationPartValue MotivationPart,
        bool RecalculateToHours,
        WorkWeekType WorkWeekType);

    public class Handler(IUnitOfWork unitOfWork)
        : IRequestHandler<Request, Operation<bool, string>>
    {
        public async ValueTask<Operation<bool, string>> Handle(Request positionRequest, CancellationToken cancellationToken)
        {
            var code = CodeValue.Create(positionRequest.Code);
            if (!code.Ok)
                return Operation.Error(code.Error);

            var repository = unitOfWork.GetRepository<Position>();
            var entity = await repository.GetFirstOrDefaultAsync(
                predicate: x => x.Code == code.Result,
                trackingType: TrackingType.Tracking);
            if (entity is null)
                return Operation.Error("Position not found!");

            var validated = ValidateModel(positionRequest.Model);
            if (!validated.Ok)
                return Operation.Error(validated.Error);

            var applyResult = ApplyChanges(entity, validated.Result!);
            if (!applyResult.Ok)
                return Operation.Error(applyResult.Error);

            repository.Update(entity);
            await unitOfWork.SaveChangesAsync();
            return unitOfWork.Result.Exception is not null
                ? Operation.Error(unitOfWork.Result.Exception.Message)
                : true;
        }

        private static Operation<ValidatedUpdate, string> ValidateModel(PositionUpdateDto model)
        {
            var workWeekType = WorkWeekTypeMapper.FromRussianString(model.WorkWeekType);
            if (!workWeekType)
                return Operation.Error("Work week type not found!");

            var newCode = CodeValue.Create(model.Code);
            if (!newCode.Ok)
                return Operation.Error(newCode.Error);

            var title = TitleValue.Create(model.Title);
            if (!title.Ok)
                return Operation.Error(title.Error);

            var baseSalary = SalaryValue.Create(model.BaseSalary);
            if (!baseSalary.Ok)
                return Operation.Error(baseSalary.Error);

            var motivationPart = MotivationPartValue.Create(model.MotivationPart);
            if (!motivationPart.Ok)
                return Operation.Error(motivationPart.Error);

            return new ValidatedUpdate(
                newCode.Result,
                title.Result,
                baseSalary.Result,
                motivationPart.Result,
                model.RecalculateToHours,
                workWeekType.Result);
        }

        private static Operation<bool, string> ApplyChanges(Position entity, ValidatedUpdate update)
        {
            var motivationResult = entity.MotivationPart.Update(update.MotivationPart, update.RecalculateToHours);
            if (!motivationResult.Ok)
                return Operation.Error(motivationResult.Error);

            var positionResult = entity.Update(
                title: update.Title,
                code: update.NewCode,
                baseSalary: update.BaseSalary,
                workWeekType: update.WorkWeekType);

            return positionResult.Ok ? true : Operation.Error(positionResult.Error);
        }
    }
}
