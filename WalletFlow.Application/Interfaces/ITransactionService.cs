using WalletFlow.Application.DTOs;

namespace WalletFlow.Application.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionResponseDto>> GetAllAsync(Guid userId);
        Task<TransactionResponseDto> GetByIdAsync(Guid id);
        Task AddAsync(TransactionCreateDto dto);
        Task UpdateAsync(Guid id, TransactionCreateDto dto);
        Task DeleteAsync(Guid id);
    }
}
