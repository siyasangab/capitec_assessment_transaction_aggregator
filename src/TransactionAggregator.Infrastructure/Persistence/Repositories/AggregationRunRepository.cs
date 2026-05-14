using Microsoft.EntityFrameworkCore;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Infrastructure.Persistence.Repositories;

public class AggregationRunRepository(TransactionAggregatorDbContext db) : IAggregationRunRepository
{
    public async Task<AggregationRun?> GetLatestAsync(CancellationToken ct = default) =>
        await db.AggregationRuns.OrderByDescending(r => r.StartedAt).FirstOrDefaultAsync(ct);

    public async Task AddAsync(AggregationRun run, CancellationToken ct = default)
    {
        db.AggregationRuns.Add(run);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(AggregationRun run, CancellationToken ct = default)
    {
        db.AggregationRuns.Update(run);
        await db.SaveChangesAsync(ct);
    }
}
