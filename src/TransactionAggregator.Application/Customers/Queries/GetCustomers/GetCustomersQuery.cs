using MediatR;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomers;

public record GetCustomersQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<CustomerDto>>;
