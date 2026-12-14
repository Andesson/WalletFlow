using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.API.Controllers.Accounts
{
    [ExcludeFromCodeCoverage]
    public sealed record CreateAccountRequest(
        string Nome,
        string Tipo,
        string Moeda,
        decimal SaldoInicial
    );   
}