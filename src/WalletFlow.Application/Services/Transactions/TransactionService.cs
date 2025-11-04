using WalletFlow.Application.Interfaces;
using WalletFlow.Application.Services.Transactions.DTO;

namespace WalletFlow.Application.Services.Transactions
{
    public class TransactionService : ITransactionService
    {
        public Task CreateTrasactionAsync(TransactionCreateDto transactionCreate)
        {
            throw new NotImplementedException();
        }
        public Task DeleteTransactionAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task UpdateTransactionAsync(int id, TransactionCreateDto transactionUpdate)
        {
            throw new NotImplementedException();
        }

    }
}
