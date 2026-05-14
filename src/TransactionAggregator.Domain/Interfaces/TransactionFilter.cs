using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Domain.Interfaces;

public record TransactionFilter(
    Guid? CustomerId = null,
    TransactionCategory? Category = null,
    TransactionType? Type = null,
    DataSourceName? DataSource = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null);
