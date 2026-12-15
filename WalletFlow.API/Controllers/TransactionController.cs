using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.API.Requests;
using WalletFlow.Application.Features.Transactions;

namespace WalletFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/transactions")]
[ExcludeFromCodeCoverage]
public sealed class TransactionController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateTransactionRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateTransactionCommand(request.Title, request.Description,
            request.Amount, request.Type, request.Date, request.AccountId, request.CategoryId, request.IsRecurring, request.GroupId), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(TransactionPageResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? type,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? accountId,
        [FromQuery] Guid? groupId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default) =>
        Ok(await mediator.Send(new GetTransactionsQuery(from, to, type, categoryId, accountId, page, pageSize, groupId), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await mediator.Send(new GetTransactionQuery(id), ct));

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, UpdateTransactionRequest request, CancellationToken ct) =>
        Ok(await mediator.Send(new UpdateTransactionCommand(id, request.Title, request.Description,
            request.Amount, request.Type, request.Date, request.AccountId, request.CategoryId, request.IsRecurring, request.GroupId), ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await mediator.Send(new DeleteTransactionCommand(id), ct);
        return NoContent();
    }
}
