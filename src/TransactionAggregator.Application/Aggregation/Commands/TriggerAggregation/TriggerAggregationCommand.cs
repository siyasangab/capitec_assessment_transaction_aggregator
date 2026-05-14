using MediatR;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.Application.Aggregation.Commands.TriggerAggregation;

public record TriggerAggregationCommand(int LookbackMonths = 6) : IRequest<AggregationRunDto>;
