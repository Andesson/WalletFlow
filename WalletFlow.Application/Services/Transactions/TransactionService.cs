using WalletFlow.Application.DTOs;
using WalletFlow.Application.Interfaces;
using WalletFlow.Application.Mappers;
using WalletFlow.Application.Validators;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Services.Transactions
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;
        private readonly TransactionValidator _validations;

        public TransactionService(ITransactionRepository repository, TransactionValidator validations)
        {
            _repository = repository;
            _validations = validations;
        }

        public async Task<IEnumerable<TransactionResponseDto>> GetAllAsync(Guid userId)
        {
            var transactions = await _repository.GetAllAsync(userId);
            return transactions.Select(t => t.ToDto()).ToList();
        }

        public async Task<TransactionResponseDto> GetByIdAsync(Guid id)
        {
            var transaction = await GetTransactionOrThrowAsync(id);
            return transaction.ToDto();
        }

        public async Task AddAsync(TransactionCreateDto dto)
        {
            ValidateOrThrow(dto);
            var type = dto.Type == 1 ? TransactionType.Income : TransactionType.Expense;
            var transaction = Transaction.Create(dto.Title, dto.Description ?? "", dto.Amount, type, dto.Date, dto.UserId);
            await _repository.AddAsync(transaction);
        }

        public async Task UpdateAsync(Guid id, TransactionCreateDto dto)
        {
            ValidateOrThrow(dto);
            var existing = await GetTransactionOrThrowAsync(id);
            var type = dto.Type == 1 ? TransactionType.Income : TransactionType.Expense;
            existing.Update(dto.Title, dto.Description ?? "", dto.Amount, type, dto.Date, dto.IsRecurring);
            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(Guid id)
        {
            await GetTransactionOrThrowAsync(id);
            await _repository.DeleteAsync(id);
        }

        private async Task<Transaction> GetTransactionOrThrowAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id)
                ?? throw new DomainException(TrasactionErrors.NotExists);
        }

        private void ValidateOrThrow(TransactionCreateDto dto)
        {
            if (_validations.TryValidate(dto, out var error))
                throw new DomainException(error!);
        }
    }
}
