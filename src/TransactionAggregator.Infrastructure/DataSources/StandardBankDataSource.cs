using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Infrastructure.DataSources;

public class StandardBankDataSource : ITransactionDataSource
{
    public DataSourceName SourceName => DataSourceName.StandardBank;

    public Task<IReadOnlyList<RawTransaction>> FetchTransactionsAsync(
        string externalCustomerId, DateRange range, CancellationToken ct = default)
    {
        var merchants = MockTransactionData.GetMerchantsForSource("SBS");
        var result = MockTransactionData.Generate(externalCustomerId, range.From, range.To, merchants, "SBS");
        return Task.FromResult(result);
    }
}
