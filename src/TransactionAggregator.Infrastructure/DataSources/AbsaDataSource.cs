using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Infrastructure.DataSources;

public class AbsaDataSource : ITransactionDataSource
{
    public DataSourceName SourceName => DataSourceName.Absa;

    public Task<IReadOnlyList<RawTransaction>> FetchTransactionsAsync(
        string externalCustomerId, DateRange range, CancellationToken ct = default)
    {
        var merchants = MockTransactionData.GetMerchantsForSource("ABS");
        var result = MockTransactionData.Generate(externalCustomerId, range.From, range.To, merchants, "ABS");
        return Task.FromResult(result);
    }
}
