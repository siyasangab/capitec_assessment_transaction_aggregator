using MediatR;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Customers.Queries.GetCustomers;

public class GetCustomersQueryHandler(ICustomerRepository repository)
    : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
{
    public async Task<PagedResult<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken ct)
    {
        var items = await repository.GetPagedAsync(request.Page, request.PageSize, ct);
        var total = await repository.GetCountAsync(ct);
        return new PagedResult<CustomerDto>(items.Select(CustomerDto.FromEntity).ToList(), request.Page, request.PageSize, total);
    }
}
