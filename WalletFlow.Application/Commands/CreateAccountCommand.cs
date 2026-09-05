using MediatR;
using WalletFlow.Application.DTOs;

namespace WalletFlow.Application.Commands;
public sealed record CreateAccountCommand(
    Guid Id,
    string Name,
    string Email) : IRequest<Result<Guid>>;