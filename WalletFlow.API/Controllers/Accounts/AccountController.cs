using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.API.Requests;
using WalletFlow.Application.Features.Accounts;

namespace WalletFlow.API.Controllers.Accounts;

[Authorize]
[ApiController]
[Route("api/v1/accounts")]
[ExcludeFromCodeCoverage]
public sealed class AccountController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(WalletFlow.API.Requests.CreateAccountRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateAccountCommand(request.Name, request.Type, request.OpeningBalance), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AccountResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await mediator.Send(new GetAccountsQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await mediator.Send(new GetAccountQuery(id), ct));

    [HttpGet("{id:guid}/balance")]
    [ProducesResponseType(typeof(AccountBalanceResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBalance(Guid id, CancellationToken ct) =>
        Ok(await mediator.Send(new GetAccountBalanceQuery(id), ct));

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, UpdateAccountRequest request, CancellationToken ct) =>
        Ok(await mediator.Send(new UpdateAccountCommand(id, request.Name, request.Type), ct));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await mediator.Send(new DeleteAccountCommand(id), ct);
        return NoContent();
    }
}
