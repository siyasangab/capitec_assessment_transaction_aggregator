using MediatR;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Application.Transactions.Queries.GetTransactions;

public record GetTransactionsQuery(
    Guid? CustomerId = null,
    TransactionCategory? Category = null,
    TransactionType? Type = null,
    DataSourceName? DataSource = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<TransactionDto>>;
