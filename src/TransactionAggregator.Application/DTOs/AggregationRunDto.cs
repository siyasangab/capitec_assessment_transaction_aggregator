using TransactionAggregator.Domain.Entities;

namespace TransactionAggregator.Application.DTOs;

public record AggregationRunDto(
    Guid Id,
    DateTime StartedAt,
    DateTime? CompletedAt,
    string Status,
    int TransactionsIngested,
    string? ErrorMessage)
{
    public static AggregationRunDto FromEntity(AggregationRun run) => new(
        run.Id,
        run.StartedAt,
        run.CompletedAt,
        run.Status.ToString(),
        run.TransactionsIngested,
        run.ErrorMessage);
}
