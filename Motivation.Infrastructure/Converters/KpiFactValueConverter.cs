using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Motivation.Domain.Entities.Kpis;
using Motivation.Domain.ValueObjects;

namespace Motivation.Infrastructure.Converters;

/// <summary>
/// Конвертер EF Core для сериализации и материализации полиморфного <see cref="KpiFact"/> в JSONB-колонку.
/// </summary>
internal sealed class KpiFactValueConverter : ValueConverter<KpiFact?, string?>
{
    public KpiFactValueConverter()
        : base(
            fact => Serialize(fact),
            json => Deserialize(json))
    {
    }

    private static string? Serialize(KpiFact? fact) => fact switch
    {
        null => null,
        PlannedKpiFact planned => JsonSerializer.Serialize(new
        {
            Fact = planned.Fact.Value,
            Achievement = planned.Achievement.Value,
            BonusPercent = planned.BonusPercent.Value,
            BonusAmount = planned.BonusAmount.Value
        }),
        ProgressiveKpiFact progressive => JsonSerializer.Serialize(new
        {
            Fact = progressive.Fact.Value,
            BonusAmount = progressive.BonusAmount.Value
        }),
        _ => throw new ArgumentOutOfRangeException(nameof(fact))
    };

    private static KpiFact? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("Fact", out var factElement)
            || !root.TryGetProperty("BonusAmount", out var bonusAmountElement))
        {
            return null;
        }

        var factValue = FactValue.Create(factElement.GetDecimal()).Result;
        var bonusAmount = BonusAmountValue.Create(bonusAmountElement.GetDecimal()).Result;

        if (root.TryGetProperty("Achievement", out var achievementElement)
            && achievementElement.ValueKind != JsonValueKind.Null
            && root.TryGetProperty("BonusPercent", out var bonusPercentElement)
            && bonusPercentElement.ValueKind != JsonValueKind.Null)
        {
            var achievement = AchievementValue.Create(achievementElement.GetDecimal()).Result;
            var bonusPercent = BonusPercentValue.Create(bonusPercentElement.GetDecimal()).Result;
            return PlannedKpiFact.Create(factValue, achievement, bonusPercent, bonusAmount).Result;
        }

        return ProgressiveKpiFact.Create(factValue, bonusAmount).Result;
    }
}
