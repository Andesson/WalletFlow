using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletFlow.Application.Commands;
using WalletFlow.Application.Features;

namespace WalletFlow.API.Controllers.Users;

[ApiController]
[Route("api/v1/users")]
[ExcludeFromCodeCoverage]
public sealed class UserController(IMediator mediator) : ControllerBase
{
	[HttpPost]
	[ProducesResponseType(typeof(UserCreatedResponse), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
	{
		var userId = await mediator.Send(new CreateUserCommand(request.Name, request.Email, request.Password), ct);
		return StatusCode(StatusCodes.Status201Created, new UserCreatedResponse(userId));
	}

	[Authorize]
	[HttpGet("me")]
	[ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
	public async Task<IActionResult> GetCurrent(CancellationToken ct) =>
		Ok(await mediator.Send(new GetCurrentUserQuery(), ct));

	[Authorize]
	[HttpPut("me")]
	[ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
	public async Task<IActionResult> UpdateCurrent([FromBody] UpdateCurrentUserRequest request, CancellationToken ct) =>
		Ok(await mediator.Send(new UpdateCurrentUserCommand(request.Name, request.Email), ct));
}

[ExcludeFromCodeCoverage]
public sealed record UpdateCurrentUserRequest(string Name, string Email);
