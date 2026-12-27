using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.Contracts.Dto;
using Motivation.Domain.Enum;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.BasketComplexityKpiCalculator.Filters;

public sealed class ComplexityMasterCustomerFilter : IFilter<CustomerTransactionDto>
{
    private readonly IHierarchyService _hierarchyService;
    private HashSet<string> _includeCodes = [];
    private HashSet<string> _excludeCodes = [];

    public ComplexityMasterCustomerFilter(IHierarchyService hierarchyService)
    {
        _hierarchyService = hierarchyService;
    }

    public int Index => 1;

    public KpiFilterType FilterType => KpiFilterType.Customer;

    public void Initialize(IEnumerable<KpiFilterDto> filters)
    {
        if (filters is null)
        {
            _includeCodes = [];
            _excludeCodes = [];
            return;
        }

        var validFilters = filters
            .Where(x => !string.IsNullOrWhiteSpace(x.Title))
            .ToList();

        _includeCodes = validFilters.Where(x => x.Include).Select(x => x.Title).ToHashSet(StringComparer.OrdinalIgnoreCase);
        _excludeCodes = validFilters.Where(x => !x.Include).Select(x => x.Title).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<CustomerTransactionDto> Apply(IEnumerable<CustomerTransactionDto> models)
    {
        if (IsEmpty)
            return models;

        return models
            .Where(IsSatisfiedBy)
            .ToList();
    }

    public bool IsSatisfiedBy(CustomerTransactionDto entity)
    {
        if (entity is null)
            return false;

        if (IsEmpty)
            return true;

        var customerCodes = GetHierarchyCodes(entity.Customer);

        if (_includeCodes.Count > 0 && !customerCodes.Overlaps(_includeCodes))
            return false;

        if (_excludeCodes.Count > 0 && customerCodes.Overlaps(_excludeCodes))
            return false;

        return true;
    }

    private HashSet<string> GetHierarchyCodes(CustomerDto? customer)
    {
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (customer is null)
            return codes;

        codes.UnionWith(_hierarchyService.GetCustomerGroupHierarchy(customer));

        if (!string.IsNullOrWhiteSpace(customer.MasterCustomer?.Code))
            codes.UnionWith(_hierarchyService.GetCustomerGroupHierarchy(customer.MasterCustomer));

        return codes;
    }

    private bool IsEmpty => _includeCodes.Count == 0 && _excludeCodes.Count == 0;
}
