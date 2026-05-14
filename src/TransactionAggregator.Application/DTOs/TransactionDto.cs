using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Application.DTOs;

public record TransactionDto(
    Guid Id,
    Guid CustomerId,
    string ExternalId,
    string DataSource,
    decimal Amount,
    string Currency,
    string Type,
    string Category,
    string Description,
    string MerchantName,
    DateOnly TransactionDate,
    DateTime CreatedAt)
{
    public static TransactionDto FromEntity(Transaction t) => new(
        t.Id,
        t.CustomerId,
        t.ExternalId,
        t.DataSource.ToString(),
        t.Amount.Amount,
        t.Amount.Currency,
        t.Type.ToString(),
        t.Category.ToString(),
        t.Description,
        t.MerchantName,
        t.TransactionDate,
        t.CreatedAt);
}
