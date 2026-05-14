using FluentAssertions;
using Moq;
using TransactionAggregator.Application.Customers.Queries.GetCustomerSummary;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.UnitTests.Handlers;

public class GetCustomerSummaryQueryHandlerTests
{
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<ITransactionRepository> _transactionRepoMock = new();
    private readonly GetCustomerSummaryQueryHandler _sut;

    public GetCustomerSummaryQueryHandlerTests()
    {
        _sut = new GetCustomerSummaryQueryHandler(_customerRepoMock.Object, _transactionRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsCorrectSummary()
    {
        var customer = Customer.Create("Test User", "test@example.com", "NDB-001");
        var transactions = new List<Transaction>
        {
            Transaction.Create(customer.Id, "EXT-001", DataSourceName.NedBank, new Money(20000m), TransactionType.Credit, TransactionCategory.Income, "Salary", "EMPLOYER", new DateOnly(2025, 1, 1)),
            Transaction.Create(customer.Id, "EXT-002", DataSourceName.NedBank, new Money(500m), TransactionType.Debit, TransactionCategory.Groceries, "Groceries", "SHOPRITE", new DateOnly(2025, 1, 5)),
            Transaction.Create(customer.Id, "EXT-003", DataSourceName.NedBank, new Money(300m), TransactionType.Debit, TransactionCategory.Dining, "Dining", "NANDOS", new DateOnly(2025, 1, 10)),
        };

        _customerRepoMock.Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _transactionRepoMock.Setup(r => r.GetByCustomerAsync(customer.Id, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        var result = await _sut.Handle(new GetCustomerSummaryQuery(customer.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.TotalIncome.Should().Be(20000m);
        result.TotalSpend.Should().Be(800m);
        result.NetBalance.Should().Be(19200m);
        result.TransactionCount.Should().Be(3);
    }

    [Fact]
    public async Task Handle_NonExistingCustomer_ReturnsNull()
    {
        _customerRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var result = await _sut.Handle(new GetCustomerSummaryQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeNull();
    }
}
