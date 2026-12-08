using Calabonga.OperationResults;
using Motivation.Domain.Enum;
using Motivation.Domain.Events.KpiDomainEvents;
using Motivation.Domain.ValueObjects;

namespace Motivation.Domain.Entities.Kpis;

public sealed class ExternalSourceKpi : Kpi
{
    public ExternalSourceKpi(
        TitleValue title,
        CodeValue code,
        Guid id,
        AbbreviationValue abbreviation,
        CalculationType calculationType)
        : base(title, code, id, abbreviation, calculationType) { }

    public ExternalSourceKeyValue ExternalSourceKey { get; private set; } = null!;

    public override KpiType KpiType => KpiType.ExternalSource;

    public static Operation<ExternalSourceKpi, string> Create(
        TitleValue title,
        CodeValue code,
        AbbreviationValue abbreviation,
        CalculationType calculationType,
        MeasurementUnit measurementUnit,
        ExternalSourceKeyValue externalSourceKey)
    {
        if (title is null)
            return Operation.Error("Title is null!");
        if (code is null)
            return Operation.Error("Code is null!");
        if (abbreviation is null)
            return Operation.Error("Abbreviation is null!");
        if (externalSourceKey is null)
            return Operation.Error("ExternalSourceKey is null!");

        var kpi = new ExternalSourceKpi(title, code, Guid.CreateVersion7(), abbreviation, calculationType)
        {
            ExternalSourceKey = externalSourceKey
        };

        var setMeasurementUnit = kpi.SetMeasurementUnit(measurementUnit);
        if (!setMeasurementUnit.Ok)
            return Operation.Error(setMeasurementUnit.Error);

        kpi.RaiseDomainEvent(new KpiCreatedDomainEvent(kpi.Id));

        return kpi;
    }

    public Operation<ExternalSourceKpi, string> Update(
        TitleValue title,
        CodeValue code,
        CalculationType calculationType,
        AbbreviationValue abbreviation,
        MeasurementUnit measurementUnit,
        ExternalSourceKeyValue externalSourceKey)
    {
        if (title is null)
            return Operation.Error("Title is null!");
        if (code is null)
            return Operation.Error("Code is null!");
        if (abbreviation is null)
            return Operation.Error("Abbreviation is null!");
        if (externalSourceKey is null)
            return Operation.Error("ExternalSourceKey is null!");

        Title = title;
        Code = code;
        Abbreviation = abbreviation;
        ExternalSourceKey = externalSourceKey;

        var setCalculationType = SetCalculationType(calculationType);
        if (!setCalculationType.Ok)
            return Operation.Error(setCalculationType.Error);

        var setMeasurementUnit = SetMeasurementUnit(measurementUnit);
        if (!setMeasurementUnit.Ok)
            return Operation.Error(setMeasurementUnit.Error);

        RaiseDomainEvent(new KpiUpdatedDomainEvent(Id));

        return this;
    }
}
