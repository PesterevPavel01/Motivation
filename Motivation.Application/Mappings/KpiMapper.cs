using Calabonga.OperationResults;
using Motivation.Contracts.Dto;
using Motivation.Domain.Entities.Kpis;
using Motivation.Domain.Enum;

namespace Motivation.Application.Mappings;

public static class KpiMapper
{
    public static Kpi MapToConcrete(this Kpi source)
    {
        return source.KpiType switch
        {
            KpiType.Sales => (SalesKpi)source,
            KpiType.Complexity => (ComplexityKpi)source,
            KpiType.Receivables => (ReceivablesKpi)source,
            KpiType.Manual => (ManualKpi)source,
            KpiType.CompanyShareInTotalSales => (CompanyShareInTotalSalesKpi)source,
            KpiType.ExternalSource => (ExternalSourceKpi)source,
            _ => throw new ArgumentOutOfRangeException(nameof(source.KpiType), $"Unknown KPI type: {source.KpiType}")
        };
    }

    public static KpiDto MapToDto(this Kpi source)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return new KpiDto()
        {
            Title = source.Title.Value,
            Code = source.Code.Value,
            Abbreviation = source.Abbreviation.Value,
            CalculationType = source.CalculationType.ToRussianString(),
            KpiType = source.KpiType.ToRussianString(),
            ExternalSourceKey = (source as ExternalSourceKpi)?.ExternalSourceKey?.Value,
            MeasurementUnit = source.MeasurementUnit.MapToDto()!,
            CustomerFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.Customer).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.Customer)),
            SupplierFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.Supplier).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.Supplier)),
            CompanyFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.Company).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.Company)),
            ProductFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.Product).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.Product)),
            ProductStatusFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.ProductStatus).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.ProductStatus)),
            CustomerResponsibleFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.CustomerResponsible).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.CustomerResponsible)),
            ProductResponsibleFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.ProductResponsible).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.ProductResponsible)),
            SalesResponsibleFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.SalesResponsible).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.SalesResponsible)),
            TargetCompanyFilter = source.Filters.Where(x => x.KpiFilterType == KpiFilterType.TargetCompany).Select(x => new KpiFilterDto(x.Title.Value, x.Include, KpiFilterType.TargetCompany))
        };
    }
}

public static class KpiTypeMapper
{
    public static string ToRussianString(this KpiType type)
    {
        return type switch
        {
            KpiType.Sales => "Продажи",
            KpiType.Complexity => "Комплексность",
            KpiType.Receivables => "Дебиторская задолженность",
            KpiType.Manual => "Ручной ввод",
            KpiType.AcceptedOrders => "Принятые заказы",
            KpiType.Upd => "УПД",
            KpiType.PercentageOfSales => "Процент от продаж",
            KpiType.BonusPerSalesUnit => "Бонус за продажу",
            KpiType.CompanyShareInTotalSales => "Доля организации в общих продажах предприятия",
            KpiType.ExternalSource => "Внешний источник",
            _ => type.ToString()
        };
    }

    public static Operation<KpiType, string> FromRussianString(string type)
    {
        return type switch
        {
            "Продажи" => KpiType.Sales,
            "Комплексность" => KpiType.Complexity,
            "Дебиторская задолженность" => KpiType.Receivables,
            "Ручной ввод" => KpiType.Manual,
            "Принятые заказы" => KpiType.AcceptedOrders,
            "УПД" => KpiType.Upd,
            "Процент от продаж" => KpiType.PercentageOfSales,
            "Бонус за продажу" => KpiType.BonusPerSalesUnit,
            "Доля организации в общих продажах предприятия" => KpiType.CompanyShareInTotalSales,
            "Внешний источник" => KpiType.ExternalSource,
            _ => Operation.Error($"Unknown kpi type: {type}")
        };
    }
}
