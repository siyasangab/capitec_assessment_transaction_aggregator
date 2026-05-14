using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TransactionAggregator.Application.Categories.Queries;

namespace TransactionAggregator.API.Controllers;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class CategoriesController(IMediator mediator) : ControllerBase
{
    /// <summary>Returns all available transaction category names.</summary>
    /// <remarks>
    /// Use these values in the <c>category</c> filter parameter on the transactions endpoints.
    ///
    /// Categories: Groceries, Dining, Transport, Entertainment, Utilities, Healthcare, Shopping, Income, Transfer, Other.
    ///
    /// Example: <c>GET /api/v1/categories</c>
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories(CancellationToken ct) =>
        Ok(await mediator.Send(new GetCategoriesQuery(), ct));
}
