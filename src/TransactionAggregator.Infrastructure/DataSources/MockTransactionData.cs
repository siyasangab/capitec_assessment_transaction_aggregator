using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;

namespace TransactionAggregator.Infrastructure.DataSources;

internal static class MockTransactionData
{
    private static readonly (string Merchant, string Description, TransactionType Type)[] NedBankMerchants =
    [
        ("SHOPRITE CHECKERS", "Grocery purchase", TransactionType.Debit),
        ("NEDBANK ATM WITHDRAWAL", "ATM cash withdrawal", TransactionType.Debit),
        ("MCDONALDS SANDTON", "Fast food purchase", TransactionType.Debit),
        ("UBER *TRIP", "Uber ride", TransactionType.Debit),
        ("NETFLIX.COM", "Monthly subscription", TransactionType.Debit),
        ("ESKOM PREPAID", "Electricity token", TransactionType.Debit),
        ("CLICKS PHARMACY", "Pharmacy purchase", TransactionType.Debit),
        ("WOOLWORTHS FOOD", "Grocery purchase", TransactionType.Debit),
        ("STEERS BURGER", "Fast food purchase", TransactionType.Debit),
        ("GAUTRAIN TICKET", "Train fare", TransactionType.Debit),
        ("SALARY CREDIT", "Monthly salary", TransactionType.Credit),
        ("NEDBANK EFT IN", "Inter-bank transfer", TransactionType.Credit),
        ("DISCHEM PHARMACY", "Healthcare purchase", TransactionType.Debit),
        ("PICK N PAY STORES", "Grocery purchase", TransactionType.Debit),
        ("SHOWMAX SUBSCRIPTION", "Streaming subscription", TransactionType.Debit),
    ];

    private static readonly (string Merchant, string Description, TransactionType Type)[] FnbMerchants =
    [
        ("FNB EFT PAYMENT", "Inter-account transfer", TransactionType.Debit),
        ("@PAYNOW SPAR", "Grocery purchase", TransactionType.Debit),
        ("KFC ROSEBANK", "Fast food purchase", TransactionType.Debit),
        ("BOLT TECHNOLOGIES", "Ride hailing", TransactionType.Debit),
        ("DSTV SUBSCRIPTION", "TV subscription", TransactionType.Debit),
        ("CITY POWER JHB", "Prepaid electricity", TransactionType.Debit),
        ("MEDICLUB PHARMACY", "Healthcare purchase", TransactionType.Debit),
        ("CHECKERS HYPER", "Grocery purchase", TransactionType.Debit),
        ("NANDOS FOURWAYS", "Restaurant dining", TransactionType.Debit),
        ("MYCITI BUS", "Public transport", TransactionType.Debit),
        ("FNB SALARY CREDIT", "Monthly salary", TransactionType.Credit),
        ("TAKEALOT ONLINE", "Online shopping", TransactionType.Debit),
        ("ZARA SA", "Clothing purchase", TransactionType.Debit),
        ("PARKNG SANDTON CITY", "Parking fee", TransactionType.Debit),
        ("FNB ATM WITHDRAWAL", "ATM withdrawal", TransactionType.Debit),
    ];

    private static readonly (string Merchant, string Description, TransactionType Type)[] StandardBankMerchants =
    [
        ("SBSA POS SPAR RONDEBOSCH", "Grocery purchase", TransactionType.Debit),
        ("SBSA ATM CAPE TOWN", "ATM cash withdrawal", TransactionType.Debit),
        ("WIMPY RESTAURANT", "Restaurant dining", TransactionType.Debit),
        ("UBER EATS ORDER", "Food delivery", TransactionType.Debit),
        ("STER KINEKOR CINEMA", "Movie ticket", TransactionType.Debit),
        ("CAPETOWN MUNICIPAL", "Municipal services", TransactionType.Debit),
        ("MEDICLINIC CAPE TOWN", "Medical services", TransactionType.Debit),
        ("WOOLWORTHS FASHION", "Clothing purchase", TransactionType.Debit),
        ("DEBONAIRS PIZZA", "Restaurant dining", TransactionType.Debit),
        ("GOLDEN ARROW BUS", "Public transport", TransactionType.Debit),
        ("SBSA SALARY CREDIT", "Monthly salary credit", TransactionType.Credit),
        ("SBSA EFT RECEIVED", "EFT received", TransactionType.Credit),
        ("H&M CLOTHING", "Clothing purchase", TransactionType.Debit),
        ("GAME STORES", "Electronics purchase", TransactionType.Debit),
        ("VIRGIN ACTIVE GYM", "Gym membership", TransactionType.Debit),
    ];

    public static IReadOnlyList<RawTransaction> Generate(
        string externalCustomerId,
        DateOnly from,
        DateOnly to,
        (string Merchant, string Description, TransactionType Type)[] merchants,
        string sourcePrefix)
    {
        var rng = new Random(externalCustomerId.GetHashCode() ^ sourcePrefix.GetHashCode());
        var results = new List<RawTransaction>();
        var current = from;

        while (current <= to)
        {
            int txCount = rng.Next(1, 5);
            for (int i = 0; i < txCount; i++)
            {
                var (merchant, description, type) = merchants[rng.Next(merchants.Length)];
                decimal amount = type == TransactionType.Credit
                    ? Math.Round((decimal)(rng.NextDouble() * 25000 + 15000), 2)
                    : Math.Round((decimal)(rng.NextDouble() * 2000 + 10), 2);

                results.Add(new RawTransaction(
                    ExternalId: $"{sourcePrefix}-{externalCustomerId}-{current:yyyyMMdd}-{i}",
                    ExternalCustomerId: externalCustomerId,
                    Amount: amount,
                    Type: type,
                    Description: description,
                    MerchantName: merchant,
                    TransactionDate: current));
            }
            current = current.AddDays(rng.Next(1, 4));
        }
        return results;
    }

    private static readonly (string Merchant, string Description, TransactionType Type)[] AbsaMerchants =
    [
        ("ABSA ATM WITHDRAWAL", "ATM cash withdrawal", TransactionType.Debit),
        ("CHECKERS SIXTY60", "Online grocery delivery", TransactionType.Debit),
        ("STEERS ABSA CITY", "Fast food purchase", TransactionType.Debit),
        ("ABSA INSURANCE DEBIT", "Insurance premium", TransactionType.Debit),
        ("PLANET FITNESS GYM", "Gym membership", TransactionType.Debit),
        ("AMAZON PRIME VIDEO", "Streaming subscription", TransactionType.Debit),
        ("JOBURG WATER UTILITY", "Water and sewage", TransactionType.Debit),
        ("LIFE HEALTHCARE", "Medical services", TransactionType.Debit),
        ("MR PRICE FASHION", "Clothing purchase", TransactionType.Debit),
        ("CAPITEC ATM DEPOSIT", "Cash deposit", TransactionType.Credit),
        ("ABSA SALARY CREDIT", "Monthly salary", TransactionType.Credit),
        ("ABSA EFT RECEIVED", "EFT payment received", TransactionType.Credit),
        ("UBER EATS SA", "Food delivery", TransactionType.Debit),
        ("ENGEN GARAGE", "Fuel purchase", TransactionType.Debit),
        ("SPAR TOPS LIQUOR", "Beverage purchase", TransactionType.Debit),
    ];

    public static (string Merchant, string Description, TransactionType Type)[] GetMerchantsForSource(string source) =>
        source switch
        {
            "NDB" => NedBankMerchants,
            "FNB" => FnbMerchants,
            "SBS" => StandardBankMerchants,
            "ABS" => AbsaMerchants,
            _ => NedBankMerchants
        };
}
