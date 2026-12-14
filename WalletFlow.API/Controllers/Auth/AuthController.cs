using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.Application;
using WalletFlow.Application.Commands;

namespace WalletFlow.API.Controllers.Auth;

[ApiController]
[Route("api/v1/auth")]
[ExcludeFromCodeCoverage]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(
        [FromBody] AuthRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AuthCommand(
                request.Email,
                request.Password),
            cancellationToken);

        return Ok(result);
    }
}
