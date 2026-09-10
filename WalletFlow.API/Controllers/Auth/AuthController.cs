using MediatR;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.API.Controllers.Auth.Params;
using WalletFlow.Application.Commands;

namespace WalletFlow.API.Controllers.Auth;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Route("/login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login(
        [FromBody] AuthRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AuthCommand(
                request.Email,
                request.Password), 
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(result.Error);
    }
}
