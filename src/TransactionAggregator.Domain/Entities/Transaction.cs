using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string ExternalId { get; private set; } = string.Empty;
    public DataSourceName DataSource { get; private set; }
    public Money Amount { get; private set; } = Money.Zero;
    public TransactionType Type { get; private set; }
    public TransactionCategory Category { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string MerchantName { get; private set; } = string.Empty;
    public DateOnly TransactionDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Transaction() { }

    public static Transaction Create(
        Guid customerId,
        string externalId,
        DataSourceName dataSource,
        Money amount,
        TransactionType type,
        TransactionCategory category,
        string description,
        string merchantName,
        DateOnly transactionDate)
    {
        var now = DateTime.UtcNow;
        return new Transaction
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            ExternalId = externalId,
            DataSource = dataSource,
            Amount = amount,
            Type = type,
            Category = category,
            Description = description,
            MerchantName = merchantName,
            TransactionDate = transactionDate,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void UpdateCategory(TransactionCategory category)
    {
        Category = category;
        UpdatedAt = DateTime.UtcNow;
    }
}
