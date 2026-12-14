
namespace WalletFlow.Domain.Errors;

public sealed class TransactionErrors : DomainError
{
    private TransactionErrors(string code, string message) : base(code, message)
    {
    }

    public static readonly TransactionErrors ReleaseDateFuture =
        new("Transaction.DateInFuture", "A data da transação não pode estar no futuro.");
    public static readonly TransactionErrors NotExists =
        new("Transaction.NotExists", "A transação não existe.");
    public static readonly TransactionErrors NotCreated =
        new("Transaction.NotCreated", "Erro ao salvar a transação.");
    public static readonly TransactionErrors DateRequired =
        new("Transaction.DateRequired", "A data da transação é obrigatória.");
}
