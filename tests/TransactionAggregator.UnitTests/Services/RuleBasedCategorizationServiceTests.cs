using FluentAssertions;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Services;

namespace TransactionAggregator.UnitTests.Services;

public class RuleBasedCategorizationServiceTests
{
    private readonly RuleBasedCategorizationService _sut = new();

    [Theory]
    [InlineData("SHOPRITE CHECKERS", "Grocery purchase", TransactionCategory.Groceries)]
    [InlineData("PICK N PAY STORES", "Grocery purchase", TransactionCategory.Groceries)]
    [InlineData("WOOLWORTHS FOOD", "Food purchase", TransactionCategory.Groceries)]
    [InlineData("MCDONALDS SANDTON", "Fast food", TransactionCategory.Dining)]
    [InlineData("NANDOS FOURWAYS", "Restaurant dining", TransactionCategory.Dining)]
    [InlineData("UBER *TRIP", "Uber ride", TransactionCategory.Transport)]
    [InlineData("BOLT TECHNOLOGIES", "Ride hailing", TransactionCategory.Transport)]
    [InlineData("GAUTRAIN TICKET", "Train fare", TransactionCategory.Transport)]
    [InlineData("NETFLIX.COM", "Monthly subscription", TransactionCategory.Entertainment)]
    [InlineData("SHOWMAX SUBSCRIPTION", "Streaming", TransactionCategory.Entertainment)]
    [InlineData("ESKOM PREPAID", "Electricity token", TransactionCategory.Utilities)]
    [InlineData("CITY POWER JHB", "Prepaid electricity", TransactionCategory.Utilities)]
    [InlineData("CLICKS PHARMACY", "Healthcare purchase", TransactionCategory.Healthcare)]
    [InlineData("DISCHEM PHARMACY", "Pharmacy", TransactionCategory.Healthcare)]
    [InlineData("TAKEALOT ONLINE", "Online shopping", TransactionCategory.Shopping)]
    [InlineData("ZARA SA", "Clothing purchase", TransactionCategory.Shopping)]
    [InlineData("SALARY CREDIT", "Monthly salary", TransactionCategory.Income)]
    [InlineData("FNB EFT PAYMENT", "Inter-account transfer", TransactionCategory.Transfer)]
    [InlineData("RANDOM MERCHANT XYZ", "Unknown purchase", TransactionCategory.Other)]
    public void Categorize_ReturnsExpectedCategory(string merchant, string description, TransactionCategory expected)
    {
        var result = _sut.Categorize(merchant, description);
        result.Should().Be(expected);
    }
}
