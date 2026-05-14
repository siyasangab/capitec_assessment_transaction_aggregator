using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Domain.Interfaces;

public record RawTransaction(
    string ExternalId,
    string ExternalCustomerId,
    decimal Amount,
    TransactionType Type,
    string Description,
    string MerchantName,
    DateOnly TransactionDate,
    string Currency = "ZAR");

public interface ITransactionDataSource
{
    DataSourceName SourceName { get; }
    Task<IReadOnlyList<RawTransaction>> FetchTransactionsAsync(string externalCustomerId, DateRange range, CancellationToken ct = default);
}
