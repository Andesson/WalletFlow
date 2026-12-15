using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.API.Requests;
using WalletFlow.Application.Features.TransactionGroups;

namespace WalletFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/transaction-groups")]
[ExcludeFromCodeCoverage]
public sealed class TransactionGroupController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(TransactionGroupResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateTransactionGroupRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateTransactionGroupCommand(request.Name, request.Description,
            request.StartDate, request.EndDate), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionGroupResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await mediator.Send(new GetTransactionGroupsQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TransactionGroupResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await mediator.Send(new GetTransactionGroupQuery(id), ct));

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TransactionGroupResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, UpdateTransactionGroupRequest request, CancellationToken ct) =>
        Ok(await mediator.Send(new UpdateTransactionGroupCommand(id, request.Name, request.Description,
            request.StartDate, request.EndDate), ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        await mediator.Send(new DeactivateTransactionGroupCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/transactions")]
    [ProducesResponseType(typeof(TransactionGroupResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddTransaction(Guid id, AddTransactionToGroupRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddTransactionToGroupCommand(id, request.TransactionId), ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}/transactions/{transactionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveTransaction(Guid id, Guid transactionId, CancellationToken ct)
    {
        await mediator.Send(new RemoveTransactionFromGroupCommand(id, transactionId), ct);
        return NoContent();
    }
}
