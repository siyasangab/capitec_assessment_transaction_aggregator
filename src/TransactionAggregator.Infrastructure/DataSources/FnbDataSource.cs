using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Infrastructure.DataSources;

public class FnbDataSource : ITransactionDataSource
{
    public DataSourceName SourceName => DataSourceName.FNB;

    public Task<IReadOnlyList<RawTransaction>> FetchTransactionsAsync(
        string externalCustomerId, DateRange range, CancellationToken ct = default)
    {
        var merchants = MockTransactionData.GetMerchantsForSource("FNB");
        var result = MockTransactionData.Generate(externalCustomerId, range.From, range.To, merchants, "FNB");
        return Task.FromResult(result);
    }
}
