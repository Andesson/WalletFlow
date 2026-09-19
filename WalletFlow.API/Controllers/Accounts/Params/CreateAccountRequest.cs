namespace WalletFlow.API.Controllers.Accounts
{
    public sealed record CreateAccountRequest(
        string Nome,
        string Tipo,
        string Moeda,
        decimal SaldoInicial
    );   
}