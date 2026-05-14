using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Transactions.Queries.GetTransactionById;

public record GetTransactionByIdQuery(Guid Id) : IRequest<TransactionDto?>;
