using MediatR;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Application.Aggregation.Queries.GetAggregationStatus;

public class GetAggregationStatusQueryHandler(IAggregationRunRepository repository)
    : IRequestHandler<GetAggregationStatusQuery, AggregationRunDto?>
{
    public async Task<AggregationRunDto?> Handle(GetAggregationStatusQuery request, CancellationToken ct)
    {
        var run = await repository.GetLatestAsync(ct);
        return run is null ? null : AggregationRunDto.FromEntity(run);
    }
}
