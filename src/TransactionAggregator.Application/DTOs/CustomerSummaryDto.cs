namespace TransactionAggregator.Application.DTOs;

public record CustomerSummaryDto(
    Guid CustomerId,
    decimal TotalSpend,
    decimal TotalIncome,
    decimal NetBalance,
    int TransactionCount,
    string Currency = "ZAR");
