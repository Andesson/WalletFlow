
namespace WalletFlow.Domain.Errors
{
    public sealed class TrasactionErrors : DomainError
    {
        private TrasactionErrors(string code, string message)
            : base(code, message) { }
        public static readonly TrasactionErrors ReleaseDateFuture =
            new("Movie.ReleaseDateFuture", "A data de lançamento não pode ser no futuro.");
        public static readonly TrasactionErrors NotExists =
            new("Transaction.NotExists", "A transação não existe.");
        public static readonly TrasactionErrors NotCreated =
            new("Transaction.NotCreated", "Erro ao salvar Transação");
    }
}
