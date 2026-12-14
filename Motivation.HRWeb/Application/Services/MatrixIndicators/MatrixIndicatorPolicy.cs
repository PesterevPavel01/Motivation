namespace Motivation.HRWeb.Application.Services.MatrixIndicators;

/// <inheritdoc />
public sealed class MatrixIndicatorPolicy : IMatrixIndicatorPolicy
{
    private const decimal WorkedHoursThresholdRatio = 0.75m;
    private const decimal AchievementSuccessThreshold = 100m;
    private const decimal AchievementWarningThreshold = 90m;

    public bool IsWorkedHoursNormMet(decimal? actualHours, decimal? standardHours)
    {
        if (standardHours is not > 0m)
            return false;

        var worked = actualHours ?? 0m;
        return worked >= standardHours.Value * WorkedHoursThresholdRatio;
    }

    public MatrixIndicatorStatus EvaluateWorkedHours(decimal? actualHours, decimal? standardHours)
        => IsWorkedHoursNormMet(actualHours, standardHours)
            ? MatrixIndicatorStatus.Success
            : MatrixIndicatorStatus.Danger;

    public MatrixIndicatorStatus EvaluateAchievement(decimal achievement) => achievement switch
    {
        >= AchievementSuccessThreshold => MatrixIndicatorStatus.Success,
        >= AchievementWarningThreshold => MatrixIndicatorStatus.Warning,
        _ => MatrixIndicatorStatus.Danger
    };
}
