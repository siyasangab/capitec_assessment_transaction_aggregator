using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionAggregator.Application.Aggregation.Commands.TriggerAggregation;
using TransactionAggregator.Application.Aggregation.Queries.GetAggregationStatus;
using TransactionAggregator.Application.DTOs;

namespace TransactionAggregator.API.Controllers;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class AggregationController(IMediator mediator) : ControllerBase
{
    /// <summary>Triggers a full aggregation run across all configured data sources.</summary>
    /// <remarks>
    /// Pulls transactions from NedBank, FNB, StandardBank, and Absa for all customers,
    /// categorizes them, and upserts them into the database. Duplicate transactions
    /// (matched by external ID and source) are skipped.
    ///
    /// The background worker runs this automatically on a configurable interval (default 60 min).
    /// Use this endpoint to force an immediate refresh.
    ///
    /// Example: <c>POST /api/v1/aggregation/trigger?lookbackMonths=3</c>
    /// </remarks>
    /// <param name="lookbackMonths">How many months of history to pull from each source (default 6).</param>
    [HttpPost("trigger")]
    [ProducesResponseType(typeof(AggregationRunDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Trigger([FromQuery] int lookbackMonths = 6, CancellationToken ct = default)
    {
        var result = await mediator.Send(new TriggerAggregationCommand(lookbackMonths), ct);
        return Ok(result);
    }

    /// <summary>Returns the details of the most recent aggregation run.</summary>
    /// <remarks>
    /// Includes start time, completion time, status (Running / Completed / Failed),
    /// number of transactions ingested, and any error message on failure.
    ///
    /// Returns 404 if no aggregation has ever been triggered.
    ///
    /// Example: <c>GET /api/v1/aggregation/status</c>
    /// </remarks>
    [HttpGet("status")]
    [ProducesResponseType(typeof(AggregationRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Status(CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetAggregationStatusQuery(), ct);
        return result is null ? NotFound(new { message = "No aggregation runs found." }) : Ok(result);
    }
}
