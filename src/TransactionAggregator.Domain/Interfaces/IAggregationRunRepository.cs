using TransactionAggregator.Domain.Entities;

namespace TransactionAggregator.Domain.Interfaces;

public interface IAggregationRunRepository
{
    Task<AggregationRun?> GetLatestAsync(CancellationToken ct = default);
    Task AddAsync(AggregationRun run, CancellationToken ct = default);
    Task UpdateAsync(AggregationRun run, CancellationToken ct = default);
}
