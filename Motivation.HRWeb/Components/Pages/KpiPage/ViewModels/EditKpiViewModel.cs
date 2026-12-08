using Calabonga.OperationResults;
using Mediator;
using Motivation.Application.Mappings;
using Motivation.HRWeb.Application.Mappings;
using Motivation.HRWeb.Application.Messages.KpiMessages;
using Motivation.HRWeb.Components.Pages.KpiPage.Models;

namespace Motivation.HRWeb.Components.Pages.KpiPage.ViewModels;

public class EditKpiViewModel
{
    private readonly IMediator _mediator;

    public EditKpiViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }
    public string Title { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string CalculationType { get; set; } = string.Empty;
    public MeasurementUnitModel MeasurementUnit { get; set; } = null!;
    public string KpiType { get; set; } = string.Empty;
    public string? ExternalSourceKey { get; set; }

    private bool _customerResponsibleFilter;
    public bool CustomerResponsibleFilter
    {
        get => _customerResponsibleFilter;
        set
        {
            if (_customerResponsibleFilter == value) return;
            _customerResponsibleFilter = value;
            if (value)
            {
                SalesResponsibleFilter = false;
                ProductResponsibleFilter = false;
                EnsureDefaultItem(CustomerResponsibleItems);
            }
            else
            {
                ShowCustomerResponsibleGroup = false;
            }
        }
    }

    private bool _salesResponsibleFilter;
    public bool SalesResponsibleFilter
    {
        get => _salesResponsibleFilter;
        set
        {
            if (_salesResponsibleFilter == value) return;
            _salesResponsibleFilter = value;
            if (value)
            {
                CustomerResponsibleFilter = false;
                ProductResponsibleFilter = false;
                EnsureDefaultItem(SalesResponsibleItems);
            }
            else
            {
                ShowSalesResponsibleGroup = false;
            }
        }
    }

    private bool _productResponsibleFilter;
    public bool ProductResponsibleFilter
    {
        get => _productResponsibleFilter;
        set
        {
            if (_productResponsibleFilter == value) return;
            _productResponsibleFilter = value;
            if (value)
            {
                CustomerResponsibleFilter = false;
                SalesResponsibleFilter = false;
                EnsureDefaultItem(ProductResponsibleItems);
            }
            else
            {
                ShowProductResponsibleGroup = false;
            }
        }
    }

    public bool ShowCustomerResponsibleGroup { get; set; }
    public bool ShowSalesResponsibleGroup { get; set; }
    public bool ShowProductResponsibleGroup { get; set; }

    public List<KpiFilterItemModel> CustomerResponsibleItems { get; set; } = [];
    public List<KpiFilterItemModel> SalesResponsibleItems { get; set; } = [];
    public List<KpiFilterItemModel> ProductResponsibleItems { get; set; } = [];

    public void ToggleCustomerResponsibleGroup() => ShowCustomerResponsibleGroup = !ShowCustomerResponsibleGroup;
    public void ToggleSalesResponsibleGroup() => ShowSalesResponsibleGroup = !ShowSalesResponsibleGroup;
    public void ToggleProductResponsibleGroup() => ShowProductResponsibleGroup = !ShowProductResponsibleGroup;

    public void AddCustomerResponsibleItem() => CustomerResponsibleItems.Add(new KpiFilterItemModel { Include = true });
    public void AddSalesResponsibleItem() => SalesResponsibleItems.Add(new KpiFilterItemModel { Include = true });
    public void AddProductResponsibleItem() => ProductResponsibleItems.Add(new KpiFilterItemModel { Include = true });

    public void RemoveCustomerResponsibleItem(int index) => CustomerResponsibleItems.RemoveAt(index);
    public void RemoveSalesResponsibleItem(int index) => SalesResponsibleItems.RemoveAt(index);
    public void RemoveProductResponsibleItem(int index) => ProductResponsibleItems.RemoveAt(index);

    private static void EnsureDefaultItem(List<KpiFilterItemModel> items)
    {
        if (items.Count == 0)
            items.Add(new KpiFilterItemModel { Title = "default", Include = true });
    }

    private static List<KpiFilterItemModel> MapResponsibleItems(IEnumerable<Contracts.Dto.KpiFilterDto> source)
        => source.Select(x => new KpiFilterItemModel
        {
            Title = x.Title,
            Include = x.Title == "default" ? true : x.Include
        }).ToList();

    private static bool ShouldOpenGroup(List<KpiFilterItemModel> items)
        => items.Any(x => x.Title != "default");

    public List<KpiFilterItemModel> CustomerFilter { get; set; } = [];
    public List<KpiFilterItemModel> SupplierFilter { get; set; } = [];
    public List<KpiFilterItemModel> ProductFilter { get; set; } = [];
    public List<KpiFilterItemModel> ProductStatusFilter { get; set; } = [];
    public List<KpiFilterItemModel> CompanyFilter { get; set; } = [];
    public List<KpiFilterItemModel> TargetCompanyFilter { get; set; } = [];

    public bool IsSaving { get; set; } = false;
    public string? ErrorMessage { get; set; }

    public void AddCustomerFilter() => CustomerFilter.Add(new KpiFilterItemModel());
    public void AddSupplierFilter() => SupplierFilter.Add(new KpiFilterItemModel());
    public void AddProductFilter() => ProductFilter.Add(new KpiFilterItemModel());
    public void AddProductStatusFilter() => ProductStatusFilter.Add(new KpiFilterItemModel());
    public void AddCompanyFilter() => CompanyFilter.Add(new KpiFilterItemModel());
    public void AddTargetCompanyFilter() => TargetCompanyFilter.Add(new KpiFilterItemModel());

    public void RemoveCustomerFilter(int index) => CustomerFilter.RemoveAt(index);
    public void RemoveSupplierFilter(int index) => SupplierFilter.RemoveAt(index);
    public void RemoveProductFilter(int index) => ProductFilter.RemoveAt(index);
    public void RemoveProductStatusFilter(int index) => ProductStatusFilter.RemoveAt(index);
    public void RemoveCompanyFilter(int index) => CompanyFilter.RemoveAt(index);
    public void RemoveTargetCompanyFilter(int index) => TargetCompanyFilter.RemoveAt(index);

    public static EditKpiViewModel Create(IMediator mediator, KpiRowModel? kpi)
    {
        var viewModel = new EditKpiViewModel(mediator);
        if (kpi is not null)
        {
            viewModel.Title = kpi.Title;
            viewModel.Abbreviation = kpi.Abbreviation;
            viewModel.CalculationType = kpi.CalculationType;
            viewModel.MeasurementUnit = new MeasurementUnitModel() {Title = kpi.MeasurementUnit.Title, Code = kpi.MeasurementUnit.Code};
            viewModel.KpiType = kpi.KpiType;
            viewModel.ExternalSourceKey = kpi.ExternalSourceKey;
            viewModel.CustomerFilter = kpi.CustomerFilter.Select(x => new KpiFilterItemModel { Title = x.Title, Include = x.Include }).ToList();
            viewModel.SupplierFilter = kpi.SupplierFilter.Select(x => new KpiFilterItemModel { Title = x.Title, Include = x.Include }).ToList();
            viewModel.ProductFilter = kpi.ProductFilter.Select(x => new KpiFilterItemModel { Title = x.Title, Include = x.Include }).ToList();
            viewModel.ProductStatusFilter = kpi.ProductStatusFilter.Select(x => new KpiFilterItemModel { Title = x.Title, Include = x.Include }).ToList();
            viewModel.CompanyFilter = kpi.CompanyFilter.Select(x => new KpiFilterItemModel { Title = x.Title, Include = x.Include }).ToList();
            viewModel.TargetCompanyFilter = kpi.TargetCompanyFilter.Select(x => new KpiFilterItemModel { Title = x.Title, Include = x.Include }).ToList();
            viewModel.CustomerResponsibleItems = MapResponsibleItems(kpi.CustomerResponsibleFilter);
            viewModel.SalesResponsibleItems = MapResponsibleItems(kpi.SalesResponsibleFilter);
            viewModel.ProductResponsibleItems = MapResponsibleItems(kpi.ProductResponsibleFilter);
            viewModel._customerResponsibleFilter = viewModel.CustomerResponsibleItems.Count > 0;
            viewModel._salesResponsibleFilter = viewModel.SalesResponsibleItems.Count > 0;
            viewModel._productResponsibleFilter = viewModel.ProductResponsibleItems.Count > 0;
            viewModel.ShowCustomerResponsibleGroup = ShouldOpenGroup(viewModel.CustomerResponsibleItems);
            viewModel.ShowSalesResponsibleGroup = ShouldOpenGroup(viewModel.SalesResponsibleItems);
            viewModel.ShowProductResponsibleGroup = ShouldOpenGroup(viewModel.ProductResponsibleItems);
        }
        else
        {
            viewModel.Title = string.Empty;
            viewModel.Abbreviation = string.Empty;
            viewModel.CalculationType = string.Empty;
            viewModel.MeasurementUnit = new ();
            viewModel.KpiType = string.Empty;
            viewModel.ExternalSourceKey = null;
            viewModel.CustomerFilter.Clear();
            viewModel.SupplierFilter.Clear();
            viewModel.ProductFilter.Clear();
            viewModel.ProductStatusFilter.Clear();
            viewModel.CompanyFilter.Clear();
            viewModel.TargetCompanyFilter.Clear();
            viewModel.CustomerResponsibleItems.Clear();
            viewModel.SalesResponsibleItems.Clear();
            viewModel.ProductResponsibleItems.Clear();
            viewModel._customerResponsibleFilter = false;
            viewModel._salesResponsibleFilter = false;
            viewModel._productResponsibleFilter = false;
            viewModel.ShowCustomerResponsibleGroup = false;
            viewModel.ShowSalesResponsibleGroup = false;
            viewModel.ShowProductResponsibleGroup = false;
        }
        return viewModel;
    }

    public async Task<Operation<string?, string>> SaveAsync(string? code, bool isNew = false)
    {
        IsSaving = true;
        ErrorMessage = null;
        try
        {
            if (isNew)
            {
                var result = await _mediator.Send(new CreateKpi.Request(this.ToCreateDto()));
                if (!result.Ok)
                {
                    ErrorMessage = result.Error;
                    return Operation.Error(result.Error);
                }
                return result.Result.Code;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(code))
                {
                    ErrorMessage = "Code is null or white space!";
                    return Operation.Error("Code is null or white space!");
                }
                var result = await _mediator.Send(new UpdateKpi.Request(this.ToUpdateDto(code)));
                if (!result.Ok)
                {
                    ErrorMessage = result.Error;
                    return Operation.Error(result.Error);
                }
                return code;
            }
        }
        catch (Exception exception) 
        {
            ErrorMessage = exception.Message;
            return Operation.Error(exception.Message);
        }
        finally
        {
            IsSaving = false;
        }
    }

    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(Title)) { ErrorMessage = "Поле 'Наименование' обязательное."; return false; }
        if (string.IsNullOrWhiteSpace(Abbreviation)) { ErrorMessage = "Поле 'Краткое наименование' обязательное."; return false; }
        if (string.IsNullOrWhiteSpace(CalculationType)) { ErrorMessage = "Поле 'Порядок расчета' обязательное."; return false; }
        if (string.IsNullOrWhiteSpace(MeasurementUnit.Code)) { ErrorMessage = "Поле 'Единица измерения' обязательное."; return false; }
        if (string.IsNullOrWhiteSpace(KpiType)) { ErrorMessage = "Поле 'Тип' обязательное."; return false; }
        if (KpiType == Motivation.Domain.Enum.KpiType.ExternalSource.ToRussianString() && string.IsNullOrWhiteSpace(ExternalSourceKey)) { ErrorMessage = "Поле 'Внешний источник данных' обязательное."; return false; }
        if (KpiType == Motivation.Domain.Enum.KpiType.CompanyShareInTotalSales.ToRussianString() && !TargetCompanyFilter.Any(x => !string.IsNullOrWhiteSpace(x.Title))) { ErrorMessage = "Поле 'Целевые организации (делимое)' обязательное."; return false; }
        if (CustomerResponsibleFilter && !CustomerResponsibleItems.Any(x => !string.IsNullOrWhiteSpace(x.Title))) { ErrorMessage = "Для 'фильтр по клиентам менеджера' добавьте хотя бы одного сотрудника или 'default'."; return false; }
        if (SalesResponsibleFilter && !SalesResponsibleItems.Any(x => !string.IsNullOrWhiteSpace(x.Title))) { ErrorMessage = "Для 'Фильтр по ответственному за продажу' добавьте хотя бы одного сотрудника или 'default'."; return false; }
        if (ProductResponsibleFilter && !ProductResponsibleItems.Any(x => !string.IsNullOrWhiteSpace(x.Title))) { ErrorMessage = "Для 'Фильтр по ответственному за закуп' добавьте хотя бы одного сотрудника или 'default'."; return false; }
        
        return true;
    }
}