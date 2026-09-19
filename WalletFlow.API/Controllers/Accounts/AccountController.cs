using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WalletFlow.Application.Commands;
using WalletFlow.Application.Querys;

namespace WalletFlow.API.Controllers.Accounts
{
    [Authorize]
    [Route("api/v1/accounts")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("{userId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByUserId(
            Guid? userId,
            CancellationToken ct)
        {
            return Ok(await _mediator.Send(new GetAccountByUserIdQuery(userId), ct));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(
            [FromBody] CreateAccountRequest request,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { code = "UNAUTHORIZED" });

            var accountId = await _mediator.Send(
                new CreateAccountCommand(
                    userId,
                    request.Nome,
                    request.Tipo,
                    request.Moeda,
                    request.SaldoInicial),
                ct);
            return Created($"/api/v1/accounts/{accountId}", new { id = accountId });
        }
    }
}
