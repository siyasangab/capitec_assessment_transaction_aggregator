using MediatR;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerTransactions;

public record GetCustomerTransactionsQuery(
    Guid CustomerId,
    TransactionCategory? Category = null,
    TransactionType? Type = null,
    DataSourceName? DataSource = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<TransactionDto>>;
