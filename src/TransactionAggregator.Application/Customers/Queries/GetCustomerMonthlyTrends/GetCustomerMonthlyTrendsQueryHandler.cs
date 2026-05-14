using MediatR;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerMonthlyTrends;

public class GetCustomerMonthlyTrendsQueryHandler(ITransactionRepository repository)
    : IRequestHandler<GetCustomerMonthlyTrendsQuery, IReadOnlyList<MonthlyTrendDto>>
{
    public async Task<IReadOnlyList<MonthlyTrendDto>> Handle(GetCustomerMonthlyTrendsQuery request, CancellationToken ct)
    {
        var range = DateRange.LastNMonths(request.Months);
        var txns = await repository.GetByCustomerAsync(request.CustomerId, range.From, range.To, ct);

        return txns
            .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
            .Select(g => new MonthlyTrendDto(
                g.Key.Year,
                g.Key.Month,
                g.Where(t => t.Type == TransactionType.Debit).Sum(t => t.Amount.Amount),
                g.Where(t => t.Type == TransactionType.Credit).Sum(t => t.Amount.Amount),
                g.Where(t => t.Type == TransactionType.Credit).Sum(t => t.Amount.Amount) -
                g.Where(t => t.Type == TransactionType.Debit).Sum(t => t.Amount.Amount),
                g.Count()))
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToList();
    }
}
