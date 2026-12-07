using Calabonga.OperationResults;
using Calabonga.UnitOfWork;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Motivation.Contracts.Dto.CalculateDto;
using Motivation.Domain.Entities.Kpis;
using Motivation.Domain.ValueObjects;

namespace Motivation.KpiService.Application.Messaging.Calculation;

public class SetKpiValue
{
    public record Request(KpiCalculationTaskResult Result) : IRequest<Operation<bool, string>>;

    public class Handler(IUnitOfWork unitOfWork, ILogger<Handler> logger)
        : IRequestHandler<Request, Operation<bool, string>>
    {
        public async ValueTask<Operation<bool, string>> Handle(Request request, CancellationToken cancellationToken)
        {
            if (request.Result.PeriodFrom > request.Result.PeriodTo)
            {
                return Operation.Error("DateStart cannot be greater than DateEnd.");
            }

            var repository = unitOfWork.GetRepository<PositionKpi>();

            var positionKpi = await repository.GetFirstOrDefaultAsync(
                predicate: x => x.Id == request.Result.PositionKpiId,
                include: query => query
                    .Include(x => x.TargetHistory)
                        .ThenInclude(x => x.Employee!),
                trackingType: TrackingType.Tracking);

            if (positionKpi is null)
            {
                return Operation.Error("Position kpi not found!");
            }

            var target = positionKpi.TargetHistory
                .FirstOrDefault(x =>
                    x.ValidFrom >= request.Result.PeriodFrom
                    && x.ValidTo <= request.Result.PeriodTo
                    && x.Employee.Id == request.Result.EmployeeId);

            if (target is null)
            {
                return Operation.Error("Target not found!");
            }

            var applyResult = request.Result switch
            {
                PlannedKpiCalculationTaskResult planned => ApplyPlannedFact(target, planned),
                ProgressiveKpiCalculationTaskResult progressive => ApplyProgressiveFact(target, progressive),
                _ => Operation.Error($"Unsupported calculation result type: {request.Result.GetType().Name}")
            };

            if (!applyResult.Ok)
            {
                return Operation.Error(applyResult.Error);
            }

            repository.Update(positionKpi);

            await unitOfWork.SaveChangesAsync();

            if (unitOfWork.Result.Exception is not null)
            {
                return Operation.Error(unitOfWork.Result.Exception.Message);
            }

            return true;
        }

        private static Operation<bool, string> ApplyPlannedFact(
            KpiTarget target,
            PlannedKpiCalculationTaskResult result)
        {
            var fact = FactValue.Create(result.Value);
            if (!fact.Ok) return Operation.Error(fact.Error);

            var achievement = AchievementValue.Create(result.Achievement);
            if (!achievement.Ok) return Operation.Error(achievement.Error);

            var bonusPercent = BonusPercentValue.Create(result.BonusPercent);
            if (!bonusPercent.Ok) return Operation.Error(bonusPercent.Error);

            var bonusAmount = BonusAmountValue.Create(result.BonusAmount);
            if (!bonusAmount.Ok) return Operation.Error(bonusAmount.Error);

            var created = PlannedKpiFact.Create(fact.Result, achievement.Result, bonusPercent.Result, bonusAmount.Result);
            if (!created.Ok) return Operation.Error(created.Error);

            return target.SetFact(created.Result);
        }

        private static Operation<bool, string> ApplyProgressiveFact(
            KpiTarget target,
            ProgressiveKpiCalculationTaskResult result)
        {
            var fact = FactValue.Create(result.Value);
            if (!fact.Ok) return Operation.Error(fact.Error);

            var bonusAmount = BonusAmountValue.Create(result.BonusAmount);
            if (!bonusAmount.Ok) return Operation.Error(bonusAmount.Error);

            var created = ProgressiveKpiFact.Create(fact.Result, bonusAmount.Result);
            if (!created.Ok) return Operation.Error(created.Error);

            return target.SetFact(created.Result);
        }
    }
}
