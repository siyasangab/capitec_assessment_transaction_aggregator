using MediatR;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Transactions.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler(ITransactionRepository repository)
    : IRequestHandler<GetTransactionByIdQuery, TransactionDto?>
{
    public async Task<TransactionDto?> Handle(GetTransactionByIdQuery request, CancellationToken ct)
    {
        var transaction = await repository.GetByIdAsync(request.Id, ct);
        return transaction is null ? null : TransactionDto.FromEntity(transaction);
    }
}
