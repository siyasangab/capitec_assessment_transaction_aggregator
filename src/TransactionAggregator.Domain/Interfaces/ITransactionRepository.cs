using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Domain.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Transaction?> GetByExternalIdAsync(string externalId, DataSourceName source, CancellationToken ct = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetPagedAsync(TransactionFilter filter, int page, int pageSize, CancellationToken ct = default);
    Task UpsertRangeAsync(IEnumerable<Transaction> transactions, CancellationToken ct = default);
    Task<IReadOnlyList<Transaction>> GetByCustomerAsync(Guid customerId, DateOnly? from, DateOnly? to, CancellationToken ct = default);
}
