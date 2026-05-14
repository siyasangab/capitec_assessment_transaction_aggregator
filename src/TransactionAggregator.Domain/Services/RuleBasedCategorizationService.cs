using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Domain.Services;

public class RuleBasedCategorizationService : ITransactionCategorizationService
{
    private static readonly Dictionary<TransactionCategory, string[]> Rules = new()
    {
        [TransactionCategory.Income]        = ["salary", "payroll", "salary credit", "income", "pay credit"],
        [TransactionCategory.Transfer]      = ["eft", "inter-account", "inter-bank", "transfer", "payment received"],
        [TransactionCategory.Groceries]     = ["shoprite", "checkers", "pick n pay", "woolworths food", "spar", "grocery", "hyper", "sixty60"],
        [TransactionCategory.Dining]        = ["mcdonalds", "kfc", "nandos", "steers", "wimpy", "debonairs", "restaurant", "burger", "pizza", "dining", "uber eats", "food delivery"],
        [TransactionCategory.Transport]     = ["uber", "bolt", "gautrain", "myciti", "golden arrow", "parking", "bus", "train", "ride", "trip", "taxi", "engen", "fuel"],
        [TransactionCategory.Entertainment] = ["netflix", "showmax", "dstv", "ster-kinekor", "ster kinekor", "cinema", "movie", "streaming", "subscription", "amazon prime"],
        [TransactionCategory.Utilities]     = ["eskom", "city power", "municipal", "water", "electricity", "prepaid", "joburg water"],
        [TransactionCategory.Healthcare]    = ["clicks", "dischem", "mediclub", "mediclinic", "pharmacy", "medical", "hospital", "clinic", "healthcare", "life healthcare"],
        [TransactionCategory.Shopping]      = ["woolworths", "takealot", "zara", "h&m", "game stores", "mr price", "planet fitness", "gym", "clothing", "fashion", "electronics"],
    };

    public TransactionCategory Categorize(string merchantName, string description)
    {
        var combined = $"{merchantName} {description}".ToLowerInvariant();

        foreach (var (category, keywords) in Rules)
        {
            if (keywords.Any(k => combined.Contains(k)))
                return category;
        }

        return TransactionCategory.Other;
    }
}
