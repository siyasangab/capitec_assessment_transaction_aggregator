namespace TransactionAggregator.Application.DTOs;

public record TopMerchantDto(
    string MerchantName,
    decimal TotalSpend,
    int TransactionCount);
