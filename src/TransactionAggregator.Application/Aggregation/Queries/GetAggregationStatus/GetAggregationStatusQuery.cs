using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Aggregation.Queries.GetAggregationStatus;

public record GetAggregationStatusQuery : IRequest<AggregationRunDto?>;
