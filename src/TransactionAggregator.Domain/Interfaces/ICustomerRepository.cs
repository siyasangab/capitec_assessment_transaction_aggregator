using TransactionAggregator.Domain.Entities;

namespace TransactionAggregator.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Customer>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<int> GetCountAsync(CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Customer> customers, CancellationToken ct = default);
}
