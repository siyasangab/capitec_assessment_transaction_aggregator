using MediatR;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerTopMerchants;

public class GetCustomerTopMerchantsQueryHandler(ITransactionRepository repository)
    : IRequestHandler<GetCustomerTopMerchantsQuery, IReadOnlyList<TopMerchantDto>>
{
    public async Task<IReadOnlyList<TopMerchantDto>> Handle(GetCustomerTopMerchantsQuery request, CancellationToken ct)
    {
        var txns = await repository.GetByCustomerAsync(request.CustomerId, request.FromDate, request.ToDate, ct);

        return txns
            .Where(t => t.Type == TransactionType.Debit)
            .GroupBy(t => t.MerchantName)
            .Select(g => new TopMerchantDto(g.Key, g.Sum(t => t.Amount.Amount), g.Count()))
            .OrderByDescending(x => x.TotalSpend)
            .Take(request.Top)
            .ToList();
    }
}
