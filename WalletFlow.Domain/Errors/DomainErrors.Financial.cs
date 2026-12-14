namespace WalletFlow.Domain.Errors;

public sealed class FinancialErrors : DomainError
{
    private FinancialErrors(string code, string message) : base(code, message)
    {
    }

    public static readonly FinancialErrors AccountNotExists = new("Account.NotExists", "A conta não existe.");
    public static readonly FinancialErrors CategoryNotExists = new("Category.NotExists", "A categoria não existe.");
    public static readonly FinancialErrors TransactionNotExists = new("Transaction.NotExists", "A transação não existe.");
    public static readonly FinancialErrors AccountInactive = new("Account.Inactive", "A conta está desativada.");
    public static readonly FinancialErrors CategoryInactive = new("Category.Inactive", "A categoria está desativada.");
    public static readonly FinancialErrors CategoryTypeMismatch = new("Category.TypeMismatch", "A categoria não corresponde ao tipo da transação.");
    public static readonly FinancialErrors CategoryHasTransactions = new("Category.HasTransactions", "Não é possível alterar o tipo de uma categoria vinculada a transações.");
    public static readonly FinancialErrors AuthenticatedUserRequired = new("Auth.UserRequired", "Não foi possível identificar o usuário autenticado.");
}
