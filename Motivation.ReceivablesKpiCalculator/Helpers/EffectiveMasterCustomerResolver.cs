using Motivation.AnalyticsCore.Contracts.Models;

namespace Motivation.ReceivablesKpiCalculator.Helpers;

public static class EffectiveMasterCustomerResolver
{
    public static CustomerDto? Resolve(CustomerDto? customer)
    {
        if (!string.IsNullOrWhiteSpace(customer?.MasterCustomer?.Code))
            return customer.MasterCustomer;

        if (!string.IsNullOrWhiteSpace(customer?.Code))
            return customer;

        return null;
    }
}
