using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Application.Transactions.Queries.GetTransactionById;
using TransactionAggregator.Application.Transactions.Queries.GetTransactions;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.API.Controllers;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class TransactionsController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns a paginated, filtered list of transactions across all customers.</summary>
    /// <remarks>
    /// All filter parameters are optional and can be combined freely.
    /// Results are ordered by transaction date descending.
    ///
    /// Example: <c>GET /api/v1/transactions?category=Groceries&amp;fromDate=2025-01-01&amp;pageSize=50</c>
    /// </remarks>
    /// <param name="customerId">Filter to a specific customer.</param>
    /// <param name="category">Filter by category (e.g. Groceries, Dining, Transport).</param>
    /// <param name="type">Filter by transaction type: Debit or Credit.</param>
    /// <param name="dataSource">Filter by originating bank: NedBank, FNB, StandardBank, or Absa.</param>
    /// <param name="fromDate">Inclusive start date (yyyy-MM-dd).</param>
    /// <param name="toDate">Inclusive end date (yyyy-MM-dd).</param>
    /// <param name="minAmount">Minimum transaction amount (absolute value).</param>
    /// <param name="maxAmount">Maximum transaction amount (absolute value).</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Number of results per page (default 20, max recommended 100).</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] Guid? customerId,
        [FromQuery] TransactionCategory? category,
        [FromQuery] TransactionType? type,
        [FromQuery] DataSourceName? dataSource,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] decimal? minAmount,
        [FromQuery] decimal? maxAmount,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetTransactionsQuery(customerId, category, type, dataSource, fromDate, toDate, minAmount, maxAmount, page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>Returns a single transaction by its ID.</summary>
    /// <param name="id">The transaction GUID.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTransaction(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTransactionByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }
}
