using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.Application.Features.Financial;

namespace WalletFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1")]
[ExcludeFromCodeCoverage]
public sealed class FinancialSummaryController(IMediator mediator) : ControllerBase
{
    [HttpGet("financial-summary")]
    [ProducesResponseType(typeof(FinancialSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        Ok(await mediator.Send(new FinancialSummaryQuery(from, to), ct));

    [HttpGet("financial-summary/by-category")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryExpenseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExpensesByCategory([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        Ok(await mediator.Send(new CategoryExpenseSummaryQuery(from, to), ct));

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        Ok(await mediator.Send(new DashboardQuery(from, to), ct));
}
