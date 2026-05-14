using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerCategoryBreakdown;

public record GetCustomerCategoryBreakdownQuery(Guid CustomerId, DateOnly? FromDate = null, DateOnly? ToDate = null)
    : IRequest<IReadOnlyList<CategoryBreakdownDto>>;
