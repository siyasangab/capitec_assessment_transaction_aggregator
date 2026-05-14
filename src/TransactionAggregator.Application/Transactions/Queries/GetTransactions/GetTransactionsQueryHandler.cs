using MediatR;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Transactions.Queries.GetTransactions;

public class GetTransactionsQueryHandler(ITransactionRepository repository)
    : IRequestHandler<GetTransactionsQuery, PagedResult<TransactionDto>>
{
    public async Task<PagedResult<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken ct)
    {
        var filter = new TransactionFilter(
            request.CustomerId, request.Category, request.Type, request.DataSource,
            request.FromDate, request.ToDate, request.MinAmount, request.MaxAmount);

        var (items, total) = await repository.GetPagedAsync(filter, request.Page, request.PageSize, ct);
        return new PagedResult<TransactionDto>(items.Select(TransactionDto.FromEntity).ToList(), request.Page, request.PageSize, total);
    }
}
