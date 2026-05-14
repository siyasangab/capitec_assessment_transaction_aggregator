using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerSummary;

public record GetCustomerSummaryQuery(Guid CustomerId, DateOnly? FromDate = null, DateOnly? ToDate = null)
    : IRequest<CustomerSummaryDto?>;
