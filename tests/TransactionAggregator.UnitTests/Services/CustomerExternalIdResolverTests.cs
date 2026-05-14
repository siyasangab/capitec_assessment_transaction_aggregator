using FluentAssertions;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Services;

namespace TransactionAggregator.UnitTests.Services;

public class CustomerExternalIdResolverTests
{
    private static Customer BuildCustomer() =>
        Customer.Create("Test User", "test@example.com", "NDB-001", "FNB-001", "SBS-001", "ABS-001");

    [Theory]
    [InlineData(DataSourceName.NedBank,      "NDB-001")]
    [InlineData(DataSourceName.FNB,          "FNB-001")]
    [InlineData(DataSourceName.StandardBank, "SBS-001")]
    [InlineData(DataSourceName.Absa,         "ABS-001")]
    public void Resolve_KnownSource_ReturnsCorrectId(DataSourceName source, string expected)
    {
        var customer = BuildCustomer();
        CustomerExternalIdResolver.Resolve(customer, source).Should().Be(expected);
    }

    [Fact]
    public void Resolve_UnknownSource_ReturnsNull()
    {
        var customer = BuildCustomer();
        CustomerExternalIdResolver.Resolve(customer, (DataSourceName)99).Should().BeNull();
    }

    [Fact]
    public void Resolve_CustomerWithNullSourceId_ReturnsNull()
    {
        var customer = Customer.Create("No Bank", "no@bank.com");
        CustomerExternalIdResolver.Resolve(customer, DataSourceName.NedBank).Should().BeNull();
    }
}
