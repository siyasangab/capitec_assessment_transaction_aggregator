using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomerTopMerchants;

public record GetCustomerTopMerchantsQuery(Guid CustomerId, int Top = 10, DateOnly? FromDate = null, DateOnly? ToDate = null)
    : IRequest<IReadOnlyList<TopMerchantDto>>;
