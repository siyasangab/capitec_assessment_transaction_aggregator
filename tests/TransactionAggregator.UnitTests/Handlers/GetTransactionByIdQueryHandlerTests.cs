using FluentAssertions;
using Moq;
using TransactionAggregator.Application.Transactions.Queries.GetTransactionById;
using TransactionAggregator.Domain.Entities;
using TransactionAggregator.Domain.Enums;
using TransactionAggregator.Domain.Interfaces;
using TransactionAggregator.Domain.ValueObjects;

namespace TransactionAggregator.UnitTests.Handlers;

public class GetTransactionByIdQueryHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly GetTransactionByIdQueryHandler _sut;

    public GetTransactionByIdQueryHandlerTests()
    {
        _sut = new GetTransactionByIdQueryHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsDto()
    {
        var customerId = Guid.NewGuid();
        var transaction = Transaction.Create(
            customerId, "EXT-001", DataSourceName.NedBank,
            new Money(500m), TransactionType.Debit,
            TransactionCategory.Groceries, "Grocery purchase",
            "SHOPRITE", new DateOnly(2025, 1, 15));

        _repoMock.Setup(r => r.GetByIdAsync(transaction.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        var result = await _sut.Handle(new GetTransactionByIdQuery(transaction.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result!.Amount.Should().Be(500m);
        result.Category.Should().Be("Groceries");
        result.MerchantName.Should().Be("SHOPRITE");
    }

    [Fact]
    public async Task Handle_NonExistingId_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        var result = await _sut.Handle(new GetTransactionByIdQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeNull();
    }
}
