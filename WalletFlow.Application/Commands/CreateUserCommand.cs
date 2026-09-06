using MediatR;
using WalletFlow.Application.DTOs;

namespace WalletFlow.Application.Commands;
public sealed record CreateUserCommand(
    string Name,
    string Email,
    string Password) : IRequest<Result<Guid>>;