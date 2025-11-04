
using WalletFlow.Application.Services.Transactions.DTO;

namespace WalletFlow.Application.Interfaces
{
    public interface ITransactionService
    {
        Task CreateTrasactionAsync(TransactionCreateDto movieCreate);
        Task UpdateTransactionAsync(int id, TransactionCreateDto movieUpdate);
        Task DeleteTransactionAsync(int id);
    }
}
