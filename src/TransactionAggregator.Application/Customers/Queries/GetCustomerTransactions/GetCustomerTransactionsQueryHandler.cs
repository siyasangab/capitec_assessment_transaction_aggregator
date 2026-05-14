using MediatR;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerTransactions;

public class GetCustomerTransactionsQueryHandler(ITransactionRepository repository)
    : IRequestHandler<GetCustomerTransactionsQuery, PagedResult<TransactionDto>>
{
    public async Task<PagedResult<TransactionDto>> Handle(GetCustomerTransactionsQuery request, CancellationToken ct)
    {
        var filter = new TransactionFilter(
            request.CustomerId, request.Category, request.Type, request.DataSource,
            request.FromDate, request.ToDate);

        var (items, total) = await repository.GetPagedAsync(filter, request.Page, request.PageSize, ct);
        return new PagedResult<TransactionDto>(items.Select(TransactionDto.FromEntity).ToList(), request.Page, request.PageSize, total);
    }
}
