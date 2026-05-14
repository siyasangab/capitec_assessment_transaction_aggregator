using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionAggregator.Application.Common;
using TransactionAggregator.Application.Customers.Queries.GetCustomerCategoryBreakdown;
using TransactionAggregator.Application.Customers.Queries.GetCustomerMonthlyTrends;
using TransactionAggregator.Application.Customers.Queries.GetCustomerSummary;
using TransactionAggregator.Application.Customers.Queries.GetCustomerTopMerchants;
using TransactionAggregator.Application.Customers.Queries.GetCustomerTransactions;
using TransactionAggregator.Application.Customers.Queries.GetCustomers;
using TransactionAggregator.Application.DTOs;
using TransactionAggregator.Domain.Enums;

namespace TransactionAggregator.API.Controllers;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class CustomersController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns a paginated list of all customers.</summary>
    /// <remarks>
    /// Results are ordered by name ascending.
    ///
    /// Example: <c>GET /api/v1/customers?page=1&amp;pageSize=50</c>
    /// </remarks>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Number of results per page (default 20).</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCustomersQuery(page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>Returns paginated transactions for a specific customer.</summary>
    /// <remarks>
    /// All filter parameters are optional and can be combined freely.
    /// Results are ordered by transaction date descending.
    ///
    /// Example: <c>GET /api/v1/customers/{customerId}/transactions?category=Groceries&amp;fromDate=2025-01-01</c>
    /// </remarks>
    /// <param name="customerId">The customer GUID.</param>
    /// <param name="category">Filter by category (e.g. Groceries, Dining, Transport).</param>
    /// <param name="type">Filter by transaction type: Debit or Credit.</param>
    /// <param name="dataSource">Filter by originating bank: NedBank, FNB, StandardBank, or Absa.</param>
    /// <param name="fromDate">Inclusive start date (yyyy-MM-dd).</param>
    /// <param name="toDate">Inclusive end date (yyyy-MM-dd).</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Number of results per page (default 20).</param>
    [HttpGet("{customerId:guid}/transactions")]
    [ProducesResponseType(typeof(PagedResult<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactions(
        Guid customerId,
        [FromQuery] TransactionCategory? category,
        [FromQuery] TransactionType? type,
        [FromQuery] DataSourceName? dataSource,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new GetCustomerTransactionsQuery(customerId, category, type, dataSource, fromDate, toDate, page, pageSize), ct);
        return Ok(result);
    }

    /// <summary>Returns total spend, income, net balance, and transaction count for a customer.</summary>
    /// <remarks>
    /// Optionally scoped to a date range. Amounts are in ZAR.
    ///
    /// Example: <c>GET /api/v1/customers/{customerId}/summary?fromDate=2025-01-01&amp;toDate=2025-06-30</c>
    /// </remarks>
    /// <param name="customerId">The customer GUID.</param>
    /// <param name="fromDate">Inclusive start date (yyyy-MM-dd). Defaults to all time.</param>
    /// <param name="toDate">Inclusive end date (yyyy-MM-dd). Defaults to all time.</param>
    [HttpGet("{customerId:guid}/summary")]
    [ProducesResponseType(typeof(CustomerSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSummary(
        Guid customerId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCustomerSummaryQuery(customerId, fromDate, toDate), ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Returns spend broken down by category for a customer.</summary>
    /// <remarks>
    /// Each entry includes total amount, transaction count, and percentage share of total spend.
    /// Categories with no transactions in the period are omitted.
    ///
    /// Example: <c>GET /api/v1/customers/{customerId}/categories?fromDate=2025-01-01</c>
    /// </remarks>
    /// <param name="customerId">The customer GUID.</param>
    /// <param name="fromDate">Inclusive start date (yyyy-MM-dd). Defaults to all time.</param>
    /// <param name="toDate">Inclusive end date (yyyy-MM-dd). Defaults to all time.</param>
    [HttpGet("{customerId:guid}/categories")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryBreakdownDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories(
        Guid customerId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCustomerCategoryBreakdownQuery(customerId, fromDate, toDate), ct);
        return Ok(result);
    }

    /// <summary>Returns month-by-month spend and income trends for a customer.</summary>
    /// <remarks>
    /// Returns one entry per calendar month for the last N months, ordered oldest first.
    /// Each entry shows total spend (debits), total income (credits), net balance, and transaction count.
    ///
    /// Example: <c>GET /api/v1/customers/{customerId}/trends?months=12</c>
    /// </remarks>
    /// <param name="customerId">The customer GUID.</param>
    /// <param name="months">Number of months of history to return (default 6).</param>
    [HttpGet("{customerId:guid}/trends")]
    [ProducesResponseType(typeof(IReadOnlyList<MonthlyTrendDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTrends(
        Guid customerId,
        [FromQuery] int months = 6,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCustomerMonthlyTrendsQuery(customerId, months), ct);
        return Ok(result);
    }

    /// <summary>Returns the top N merchants by total spend for a customer.</summary>
    /// <remarks>
    /// Merchants are ranked by total debit amount descending. Optionally scoped to a date range.
    ///
    /// Example: <c>GET /api/v1/customers/{customerId}/top-merchants?top=5&amp;fromDate=2025-01-01</c>
    /// </remarks>
    /// <param name="customerId">The customer GUID.</param>
    /// <param name="top">Maximum number of merchants to return (default 10).</param>
    /// <param name="fromDate">Inclusive start date (yyyy-MM-dd). Defaults to all time.</param>
    /// <param name="toDate">Inclusive end date (yyyy-MM-dd). Defaults to all time.</param>
    [HttpGet("{customerId:guid}/top-merchants")]
    [ProducesResponseType(typeof(IReadOnlyList<TopMerchantDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopMerchants(
        Guid customerId,
        [FromQuery] int top = 10,
        [FromQuery] DateOnly? fromDate = null,
        [FromQuery] DateOnly? toDate = null,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCustomerTopMerchantsQuery(customerId, top, FromDate: fromDate, ToDate: toDate), ct);
        return Ok(result);
    }
}
