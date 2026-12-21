using Calabonga.OperationResults;
using Motivation.Domain.ValueObjects;

namespace Motivation.Domain.Entities;

public class MotivationPart
{
    private MotivationPart(MotivationPartValue motivationPartValue, bool recalculateToHours)
    {
        MotivationPartValue = motivationPartValue;
        RecalculateToHours = recalculateToHours;
    }

    public MotivationPartValue MotivationPartValue { get; private set; }
    public bool RecalculateToHours { get; private set; } = true;

    public static Operation<MotivationPart, string> Create(
        MotivationPartValue motivationPartValue,
        bool recalculateToHours)
    {
        if (motivationPartValue is null)
            return Operation.Error("Motivation part is null!");

        return new MotivationPart(motivationPartValue, recalculateToHours);
    }

    public Operation<bool, string> Update(
        MotivationPartValue motivationPartValue,
        bool recalculateToHours)
    {
        if (motivationPartValue is null)
            return Operation.Error("Motivation part is null!");

        MotivationPartValue = motivationPartValue;
        RecalculateToHours = recalculateToHours;
        return true;
    }

    public Operation<bool, string> SetRecalculateToHours(bool recalculateToHours)
    {
        RecalculateToHours = recalculateToHours;
        return true;
    }
}
