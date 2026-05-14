namespace TransactionAggregator.Application.DTOs;

public record CategoryBreakdownDto(
    string Category,
    decimal TotalAmount,
    int TransactionCount,
    decimal PercentageShare);
