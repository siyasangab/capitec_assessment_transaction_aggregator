using MediatR;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerSummary;

public class GetCustomerSummaryQueryHandler(ICustomerRepository customers, ITransactionRepository transactions)
    : IRequestHandler<GetCustomerSummaryQuery, CustomerSummaryDto?>
{
    public async Task<CustomerSummaryDto?> Handle(GetCustomerSummaryQuery request, CancellationToken ct)
    {
        var customer = await customers.GetByIdAsync(request.CustomerId, ct);
        if (customer is null) return null;

        var txns = await transactions.GetByCustomerAsync(request.CustomerId, request.FromDate, request.ToDate, ct);
        var totalSpend = txns.Where(t => t.Type == TransactionType.Debit).Sum(t => t.Amount.Amount);
        var totalIncome = txns.Where(t => t.Type == TransactionType.Credit).Sum(t => t.Amount.Amount);

        return new CustomerSummaryDto(
            request.CustomerId,
            totalSpend,
            totalIncome,
            totalIncome - totalSpend,
            txns.Count);
    }
}
