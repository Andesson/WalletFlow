using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace WalletFlow.Application.Features.Users;
[ExcludeFromCodeCoverage]
public sealed record CreateUserCommand(
    string Name,
    string Email,
    string Password) : IRequest<Guid>;
