using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Domain.Entities;

public class AggregationRun
{
    public Guid Id { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public AggregationStatus Status { get; private set; }
    public int TransactionsIngested { get; private set; }
    public string? ErrorMessage { get; private set; }

    private AggregationRun() { }

    public static AggregationRun Start() =>
        new()
        {
            Id = Guid.NewGuid(),
            StartedAt = DateTime.UtcNow,
            Status = AggregationStatus.Running
        };

    public void Complete(int transactionsIngested)
    {
        Status = AggregationStatus.Completed;
        TransactionsIngested = transactionsIngested;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string errorMessage)
    {
        Status = AggregationStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }
}
