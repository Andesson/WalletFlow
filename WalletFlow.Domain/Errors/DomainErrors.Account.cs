namespace WalletFlow.Domain.Errors;

public sealed class AccountErrors : DomainError
{
    private AccountErrors(string code, string message) : base(code, message) { }

    public static readonly AccountErrors Unauthorized = new("UNAUTHORIZED", "Usuário não autenticado.");
    public static readonly AccountErrors InvalidName = new("INVALID_ACCOUNT_NAME", "Nome da conta é obrigatório.");
    public static readonly AccountErrors InvalidType = new("INVALID_ACCOUNT_TYPE", "Tipo de conta inválido.");
    public static readonly AccountErrors InvalidCurrency = new("INVALID_CURRENCY", "Moeda inválida.");
    public static readonly AccountErrors InvalidInitialBalance = new("INVALID_INITIAL_BALANCE", "Saldo inicial inválido.");
}
