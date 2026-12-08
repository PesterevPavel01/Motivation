using Motivation.Contracts.Dto;

namespace Motivation.HRWeb.Components.Pages.KpiPage.Models;

public class KpiRowModel
{
    public string Title { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string CalculationType { get; set; } = string.Empty;
    public MeasurementUnitModel MeasurementUnit { get; set; } = null!;
    public string KpiType { get; set; } = null!;
    public string? ExternalSourceKey { get; set; }

    public List<KpiFilterDto> CustomerResponsibleFilter { get; set; } = [];
    public List<KpiFilterDto> SalesResponsibleFilter { get; set; } = [];
    public List<KpiFilterDto> ProductResponsibleFilter { get; set; } = [];

    public bool HasCustomerFilter => CustomerFilter.Any();
    public bool HasProductFilter => ProductFilter.Any();
    public bool HasProductStatusFilter => ProductStatusFilter.Any();
    public bool HasCompanyFilter => CompanyFilter.Any();
    public bool HasSupplierFilter => SupplierFilter.Any();

    public List<KpiFilterDto> CustomerFilter { get; set; } = [];
    public List<KpiFilterDto> ProductFilter { get; set; } = [];
    public List<KpiFilterDto> ProductStatusFilter { get; set; } = [];
    public List<KpiFilterDto> CompanyFilter { get; set; } = [];
    public List<KpiFilterDto> SupplierFilter { get; set; } = [];
    public List<KpiFilterDto> TargetCompanyFilter { get; set; } = [];

    public bool IsEditing { get; set; } = false;
    public bool IsSaving { get; set; } = false;
}
