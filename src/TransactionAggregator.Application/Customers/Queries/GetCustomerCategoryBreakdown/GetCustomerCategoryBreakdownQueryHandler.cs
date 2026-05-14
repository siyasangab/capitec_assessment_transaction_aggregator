using MediatR;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerCategoryBreakdown;

public class GetCustomerCategoryBreakdownQueryHandler(ITransactionRepository repository)
    : IRequestHandler<GetCustomerCategoryBreakdownQuery, IReadOnlyList<CategoryBreakdownDto>>
{
    public async Task<IReadOnlyList<CategoryBreakdownDto>> Handle(GetCustomerCategoryBreakdownQuery request, CancellationToken ct)
    {
        var txns = await repository.GetByCustomerAsync(request.CustomerId, request.FromDate, request.ToDate, ct);
        var debits = txns.Where(t => t.Type == TransactionType.Debit).ToList();
        var totalSpend = debits.Sum(t => t.Amount.Amount);

        return debits
            .GroupBy(t => t.Category)
            .Select(g => new CategoryBreakdownDto(
                g.Key.ToString(),
                g.Sum(t => t.Amount.Amount),
                g.Count(),
                totalSpend > 0 ? Math.Round(g.Sum(t => t.Amount.Amount) / totalSpend * 100, 2) : 0))
            .OrderByDescending(x => x.TotalAmount)
            .ToList();
    }
}
