using Microsoft.AspNetCore.Mvc;
using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.API.Controllers.Users.Params;

namespace WalletFlow.API.Controllers.Users;

[ApiController]
[Route("api/v1/users")]
public sealed class UserController : ControllerBase
{
	private readonly IMediator _mediator;

	public UserController(IMediator mediator)
	{
		_mediator = mediator;
	}

	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
	{
		var command = new CreateUserCommand(
            request.Name,
            request.Email,
            request.Password);

        var result = await _mediator.Send(command, cancellationToken);

		return result.IsSuccess
			? StatusCode(StatusCodes.Status201Created, result.Value)
			: BadRequest(result.Error);
	}
}
