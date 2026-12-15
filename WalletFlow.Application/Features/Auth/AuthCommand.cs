using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace WalletFlow.Application.Features.Auth
{
    [ExcludeFromCodeCoverage]
    public sealed record AuthCommand(
        string Email,
        string Password) : IRequest<AuthResponse>;
}
