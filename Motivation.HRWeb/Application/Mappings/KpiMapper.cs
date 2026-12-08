using Motivation.Application.Mappings;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.HRWeb.Components.Pages.KpiPage.Models;
using Motivation.HRWeb.Components.Pages.KpiPage.ViewModels;

namespace Motivation.HRWeb.Application.Mappings;

public static class KpiMapper
{
    public static KpiUpdateDto ToUpdateDto(this EditKpiViewModel model, string code)
    {
        return new KpiUpdateDto() {
            Code = code,
            Title = model.Title,
            KpiType = model.KpiType,
            Abbreviation = model.Abbreviation,
            CalculationType = model.CalculationType,
            MeasurementUnitCode = model.MeasurementUnit.Code,
            ExternalSourceKey = model.KpiType == KpiType.ExternalSource.ToRussianString() ? model.ExternalSourceKey : null,
            CustomerFilter = model.CustomerFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Customer)).ToList(),
            SupplierFilter = model.SupplierFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Supplier)).ToList(),
            ProductFilter = model.ProductFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Product)).ToList(),
            ProductStatusFilter = model.ProductStatusFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.ProductStatus)).ToList(),
            CompanyFilter = model.CompanyFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Company)).ToList(),
            CustomerResponsibleFilter = MapResponsibleFilter(model.CustomerResponsibleFilter, model.CustomerResponsibleItems, KpiFilterType.CustomerResponsible),
            ProductResponsibleFilter = MapResponsibleFilter(model.ProductResponsibleFilter, model.ProductResponsibleItems, KpiFilterType.ProductResponsible),
            SalesResponsibleFilter = MapResponsibleFilter(model.SalesResponsibleFilter, model.SalesResponsibleItems, KpiFilterType.SalesResponsible),
            TargetCompanyFilter = model.KpiType == KpiType.CompanyShareInTotalSales.ToRussianString()
                ? model.TargetCompanyFilter
                    .Where(x => !string.IsNullOrWhiteSpace(x.Title))
                    .DistinctBy(x => x.Title)
                    .Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.TargetCompany))
                    .ToList()
                : []
        };
    }

    public static KpiCreateDto ToCreateDto(this EditKpiViewModel model)
    {
        return new KpiCreateDto()
        {
            Title = model.Title,
            Abbreviation = model.Abbreviation,
            KpiType = model.KpiType,
            CalculationType = model.CalculationType,
            MeasurementUnitCode = model.MeasurementUnit.Code,
            ExternalSourceKey = model.KpiType == KpiType.ExternalSource.ToRussianString() ? model.ExternalSourceKey : null,
            CustomerFilter = model.CustomerFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Customer)).ToList(),
            SupplierFilter = model.SupplierFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Supplier)).ToList(),
            ProductFilter = model.ProductFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Product)).ToList(),
            ProductStatusFilter = model.ProductStatusFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.ProductStatus)).ToList(),
            CompanyFilter = model.CompanyFilter.Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.Company)).ToList(),
            CustomerResponsibleFilter = MapResponsibleFilter(model.CustomerResponsibleFilter, model.CustomerResponsibleItems, KpiFilterType.CustomerResponsible),
            ProductResponsibleFilter = MapResponsibleFilter(model.ProductResponsibleFilter, model.ProductResponsibleItems, KpiFilterType.ProductResponsible),
            SalesResponsibleFilter = MapResponsibleFilter(model.SalesResponsibleFilter, model.SalesResponsibleItems, KpiFilterType.SalesResponsible),
            TargetCompanyFilter = model.KpiType == KpiType.CompanyShareInTotalSales.ToRussianString()
                ? model.TargetCompanyFilter
                    .Where(x => !string.IsNullOrWhiteSpace(x.Title))
                    .DistinctBy(x => x.Title)
                    .Select(x => new KpiFilterDto(x.Title, x.Include, KpiFilterType.TargetCompany))
                    .ToList()
                : []
        };
    }

    private static List<KpiFilterDto> MapResponsibleFilter(bool isEnabled, List<KpiFilterItemModel> items, KpiFilterType type)
    {
        if (!isEnabled)
            return [];

        return items
            .Where(x => !string.IsNullOrWhiteSpace(x.Title))
            .DistinctBy(x => x.Title)
            .Select(x => new KpiFilterDto(x.Title, x.Include, type))
            .ToList();
    }
}
