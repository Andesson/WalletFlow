using WalletFlow.Application.core;
using WalletFlow.Application.Services.Transactions.DTO;

namespace WalletFlow.Application.Interfaces
{
    public interface ITransactionService
    {
        Task<Result<IEnumerable<TransactionResponseDto>>> GetAllAsync(Guid userId);
        Task<Result<TransactionResponseDto>> GetByIdAsync(Guid id);
        Task<Result> AddAsync(TransactionCreateDto dto);
        Task<Result> UpdateAsync(Guid id, TransactionCreateDto dto);
        Task DeleteAsync(Guid id);
    }
}
