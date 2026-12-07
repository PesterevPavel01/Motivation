using Calabonga.OperationResults;
using Motivation.Domain.Enum;
using Motivation.Domain.Events.KpiDomainEvents;
using Motivation.Domain.ValueObjects;

namespace Motivation.Domain.Entities.Kpis;

public sealed class CompanyShareInTotalSalesKpi : Kpi
{
    public CompanyShareInTotalSalesKpi(
        TitleValue title,
        CodeValue code,
        Guid id,
        AbbreviationValue abbreviation,
        CalculationType calculationType)
        : base(title, code, id, abbreviation, calculationType) { }

    public override KpiType KpiType => KpiType.CompanyShareInTotalSales;

    public static Operation<CompanyShareInTotalSalesKpi, string> Create(
        TitleValue title,
        CodeValue code,
        AbbreviationValue abbreviation,
        CalculationType calculationType,
        MeasurementUnit measurementUnit,
        List<KpiFilter> filters)
    {
        if (title is null)
            return Operation.Error("Title is null!");
        if (code is null)
            return Operation.Error("Code is null!");
        if (abbreviation is null)
            return Operation.Error("Abbreviation is null!");
        var validateFilters = ValidateTargetCompanyFilter(filters);
        if (!validateFilters.Ok)
            return Operation.Error(validateFilters.Error);

        var kpi = new CompanyShareInTotalSalesKpi(title, code, Guid.CreateVersion7(), abbreviation, calculationType);

        var setMeasurementUnit = kpi.SetMeasurementUnit(measurementUnit);
        if (!setMeasurementUnit.Ok)
            return Operation.Error(setMeasurementUnit.Error);

        var setFilters = kpi.SetFilters(filters);
        if (!setFilters.Ok)
            return Operation.Error(setFilters.Error);

        kpi.RaiseDomainEvent(new KpiCreatedDomainEvent(kpi.Id));

        return kpi;
    }

    public Operation<CompanyShareInTotalSalesKpi, string> Update(
        TitleValue title,
        CodeValue code,
        CalculationType calculationType,
        AbbreviationValue abbreviation,
        MeasurementUnit measurementUnit,
        List<KpiFilter> filters)
    {
        if (title is null)
            return Operation.Error("Title is null!");
        if (code is null)
            return Operation.Error("Code is null!");
        if (abbreviation is null)
            return Operation.Error("Abbreviation is null!");
        var validateFilters = ValidateTargetCompanyFilter(filters);
        if (!validateFilters.Ok)
            return Operation.Error(validateFilters.Error);

        Title = title;
        Code = code;
        Abbreviation = abbreviation;

        var setCalculationType = SetCalculationType(calculationType);
        if (!setCalculationType.Ok)
            return Operation.Error(setCalculationType.Error);

        var setMeasurementUnit = SetMeasurementUnit(measurementUnit);
        if (!setMeasurementUnit.Ok)
            return Operation.Error(setMeasurementUnit.Error);

        var setFilters = SetFilters(filters);
        if (!setFilters.Ok)
            return Operation.Error(setFilters.Error);

        RaiseDomainEvent(new KpiUpdatedDomainEvent(Id));

        return this;
    }

    private static Operation<bool, string> ValidateTargetCompanyFilter(List<KpiFilter> filters)
    {
        if (filters is null || !filters.Any(f => f.KpiFilterType == KpiFilterType.TargetCompany && !string.IsNullOrWhiteSpace(f.Title?.Value)))
            return Operation.Error("TargetCompany filter is required!");

        return true;
    }
}
