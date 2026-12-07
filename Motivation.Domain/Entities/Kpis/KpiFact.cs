using Calabonga.OperationResults;
using Motivation.Domain.ValueObjects;

namespace Motivation.Domain.Entities.Kpis;

public abstract class KpiFact
{
    protected KpiFact(FactValue fact, BonusAmountValue bonusAmount)
    {
        Fact = fact;
        BonusAmount = bonusAmount;
    }

    public FactValue Fact { get; }
    public BonusAmountValue BonusAmount { get; }
}

public sealed class PlannedKpiFact : KpiFact
{
    private PlannedKpiFact(
        FactValue fact,
        AchievementValue achievement,
        BonusPercentValue bonusPercent,
        BonusAmountValue bonusAmount) : base(fact, bonusAmount)
    {
        Achievement = achievement;
        BonusPercent = bonusPercent;
    }

    public AchievementValue Achievement { get; }
    public BonusPercentValue BonusPercent { get; }

    public static Operation<PlannedKpiFact, string> Create(
        FactValue fact,
        AchievementValue achievement,
        BonusPercentValue bonusPercent,
        BonusAmountValue bonusAmount)
    {
        if (fact is null) return Operation.Error("Fact is null!");
        if (achievement is null) return Operation.Error("Achievement is null!");
        if (bonusPercent is null) return Operation.Error("BonusPercent is null!");
        if (bonusAmount is null) return Operation.Error("BonusAmount is null!");

        return new PlannedKpiFact(fact, achievement, bonusPercent, bonusAmount);
    }
}

public sealed class ProgressiveKpiFact : KpiFact
{
    private ProgressiveKpiFact(
        FactValue fact,
        BonusAmountValue bonusAmount) : base(fact, bonusAmount)
    {
    }

    public static Operation<ProgressiveKpiFact, string> Create(
        FactValue fact,
        BonusAmountValue bonusAmount)
    {
        if (fact is null) return Operation.Error("Fact is null!");
        if (bonusAmount is null) return Operation.Error("BonusAmount is null!");

        return new ProgressiveKpiFact(fact, bonusAmount);
    }
}
