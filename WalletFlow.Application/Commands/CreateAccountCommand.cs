using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace WalletFlow.Application.Commands;

[ExcludeFromCodeCoverage]
public sealed record CreateAccountCommand(
    Guid UserId,
    string Nome,
    string Tipo,
    string Moeda,
    decimal SaldoInicial) : IRequest<Guid>;
