namespace Motivation.BasketComplexityKpiCalculator.Models;

public record MasterParamGroup
{
    public string MasterCode { get; init; } = string.Empty;
    public int NumberParam { get; init; }
    public decimal TotalQuantity { get; init; }
    public decimal TotalNumeratorAmount { get; init; }
    public bool HasPositiveSale { get; init; }
}
