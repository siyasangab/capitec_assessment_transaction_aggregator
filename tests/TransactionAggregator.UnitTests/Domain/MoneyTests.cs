using FluentAssertions;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Add_SameCurrency_ReturnsSum()
    {
        var a = new Money(100m);
        var b = new Money(50m);
        (a + b).Amount.Should().Be(150m);
    }

    [Fact]
    public void Add_DifferentCurrency_Throws()
    {
        var zar = new Money(100m, "ZAR");
        var usd = new Money(100m, "USD");
        var act = () => { _ = zar + usd; };
        act.Should().Throw<InvalidOperationException>();
    }
}
