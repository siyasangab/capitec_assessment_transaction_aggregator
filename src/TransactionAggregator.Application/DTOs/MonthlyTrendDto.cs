namespace TransactionAggregator.Application.DTOs;

public record MonthlyTrendDto(
    int Year,
    int Month,
    decimal TotalSpend,
    decimal TotalIncome,
    decimal NetBalance,
    int TransactionCount);
