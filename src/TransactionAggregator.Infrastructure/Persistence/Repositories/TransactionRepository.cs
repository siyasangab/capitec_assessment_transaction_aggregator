using Microsoft.EntityFrameworkCore;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Infrastructure.Persistence.Repositories;

public class TransactionRepository(TransactionAggregatorDbContext db) : ITransactionRepository
{
    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Transactions.FindAsync([id], ct);

    public async Task<Transaction?> GetByExternalIdAsync(string externalId, DataSourceName source, CancellationToken ct = default) =>
        await db.Transactions.FirstOrDefaultAsync(t => t.ExternalId == externalId && t.DataSource == source, ct);

    public async Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetPagedAsync(
        TransactionFilter filter, int page, int pageSize, CancellationToken ct = default)
    {
        var query = db.Transactions.AsQueryable();
        query = ApplyFilter(query, filter);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.TransactionDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<IReadOnlyList<Transaction>> GetByCustomerAsync(
        Guid customerId, DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var query = db.Transactions.Where(t => t.CustomerId == customerId);
        if (from.HasValue) query = query.Where(t => t.TransactionDate >= from.Value);
        if (to.HasValue) query = query.Where(t => t.TransactionDate <= to.Value);
        return await query.OrderByDescending(t => t.TransactionDate).ToListAsync(ct);
    }

    public async Task UpsertRangeAsync(IEnumerable<Transaction> transactions, CancellationToken ct = default)
    {
        var list = transactions.ToList();
        if (list.Count == 0) return;

        var source = list[0].DataSource;
        var externalIds = list.Select(t => t.ExternalId).ToList();

        var existingIds = (await db.Transactions
            .AsNoTracking()
            .Where(t => t.DataSource == source && externalIds.Contains(t.ExternalId))
            .Select(t => t.ExternalId)
            .ToListAsync(ct))
            .ToHashSet();

        var toInsert = list.Where(t => !existingIds.Contains(t.ExternalId)).ToList();
        if (toInsert.Count == 0) return;

        db.Transactions.AddRange(toInsert);
        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
    }

    private static IQueryable<Transaction> ApplyFilter(IQueryable<Transaction> query, TransactionFilter filter)
    {
        if (filter.CustomerId.HasValue)
            query = query.Where(t => t.CustomerId == filter.CustomerId.Value);
        if (filter.Category.HasValue)
            query = query.Where(t => t.Category == filter.Category.Value);
        if (filter.Type.HasValue)
            query = query.Where(t => t.Type == filter.Type.Value);
        if (filter.DataSource.HasValue)
            query = query.Where(t => t.DataSource == filter.DataSource.Value);
        if (filter.FromDate.HasValue)
            query = query.Where(t => t.TransactionDate >= filter.FromDate.Value);
        if (filter.ToDate.HasValue)
            query = query.Where(t => t.TransactionDate <= filter.ToDate.Value);
        if (filter.MinAmount.HasValue)
            query = query.Where(t => t.Amount.Amount >= filter.MinAmount.Value);
        if (filter.MaxAmount.HasValue)
            query = query.Where(t => t.Amount.Amount <= filter.MaxAmount.Value);
        return query;
    }
}
