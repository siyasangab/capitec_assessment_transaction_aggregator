using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerMonthlyTrends;

public record GetCustomerMonthlyTrendsQuery(Guid CustomerId, int Months = 6)
    : IRequest<IReadOnlyList<MonthlyTrendDto>>;
