using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Infrastructure.DataSources;

public class NedBankDataSource : ITransactionDataSource
{
    public DataSourceName SourceName => DataSourceName.NedBank;

    public Task<IReadOnlyList<RawTransaction>> FetchTransactionsAsync(
        string externalCustomerId, DateRange range, CancellationToken ct = default)
    {
        var merchants = MockTransactionData.GetMerchantsForSource("NDB");
        var result = MockTransactionData.Generate(externalCustomerId, range.From, range.To, merchants, "NDB");
        return Task.FromResult(result);
    }
}
