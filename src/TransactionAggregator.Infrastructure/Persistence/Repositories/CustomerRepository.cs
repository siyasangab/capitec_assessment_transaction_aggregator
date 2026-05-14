using Microsoft.EntityFrameworkCore;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Infrastructure.Persistence.Repositories;

public class CustomerRepository(TransactionAggregatorDbContext db) : ICustomerRepository
{
    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Customers.FindAsync([id], ct);

    public async Task<IReadOnlyList<Customer>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default) =>
        await db.Customers
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public async Task<int> GetCountAsync(CancellationToken ct = default) =>
        await db.Customers.CountAsync(ct);

    public async Task AddRangeAsync(IEnumerable<Customer> customers, CancellationToken ct = default)
    {
        db.Customers.AddRange(customers);
        await db.SaveChangesAsync(ct);
    }
}
