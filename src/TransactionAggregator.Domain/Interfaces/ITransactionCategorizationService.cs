using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.Domain.Interfaces;

public interface ITransactionCategorizationService
{
    TransactionCategory Categorize(string merchantName, string description);
}
