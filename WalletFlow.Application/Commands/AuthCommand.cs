using MediatR;
using WalletFlow.Application.DTOs;

namespace WalletFlow.Application.Commands
{
    public sealed record AuthCommand(
        string Email,
        string Password) : IRequest<Result<AuthResponse>>;
}
