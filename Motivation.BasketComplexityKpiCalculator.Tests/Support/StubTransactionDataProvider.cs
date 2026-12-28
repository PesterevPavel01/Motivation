using Motivation.AnalyticsCore.Contracts.Models;
using Motivation.KpiCalculator.Core.Interfaces;

namespace Motivation.BasketComplexityKpiCalculator.Tests.Support;

public sealed class StubTransactionDataProvider : ITransactionDataProvider<CustomerTransactionDto>
{
    private readonly IReadOnlyList<CustomerTransactionDto> _transactions;

    public StubTransactionDataProvider(IEnumerable<CustomerTransactionDto> transactions)
    {
        _transactions = transactions.ToList();
    }

    public Task<IEnumerable<CustomerTransactionDto>> GetTransactionsAsync(
        DateTime periodFrom,
        DateTime periodTo,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IEnumerable<CustomerTransactionDto>>(_transactions);
    }
}
