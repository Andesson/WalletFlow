using MediatR;

namespace WalletFlow.Application.Commands
{
    public sealed record AuthCommand(
        string Email,
        string Password) : IRequest<AuthResponse>;
}
