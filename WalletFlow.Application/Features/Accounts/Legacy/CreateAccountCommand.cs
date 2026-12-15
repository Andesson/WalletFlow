using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace WalletFlow.Application.Features.Accounts.Legacy;

[ExcludeFromCodeCoverage]
public sealed record CreateAccountCommand(
    Guid UserId,
    string Nome,
    string Tipo,
    string Moeda,
    decimal SaldoInicial) : IRequest<Guid>;
