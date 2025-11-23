using WalletFlow.Application.core;
using WalletFlow.Application.Interfaces;
using WalletFlow.Application.Mappers;
using WalletFlow.Application.Services.Transactions.DTO;
using WalletFlow.Application.Validators;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Interfaces;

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

        public async Task<Result<IEnumerable<TransactionResponseDto>>> GetAllAsync(Guid userId)
        {
            var result = await FindTransactionByUserAsync(userId);
            if (result.IsFailure)
                return Result<IEnumerable<TransactionResponseDto>>.Failure(result.Error!);
            var dtos = result.Value!.Select(t => t.ToDto()).ToList();
            return Result<IEnumerable<TransactionResponseDto>>.Success(dtos);
        }

        public async Task<Result<TransactionResponseDto>> GetByIdAsync(Guid id)
        {
            var result = await FindTransactionByIdAsync(id);
            if (result.IsFailure)
                return Result<TransactionResponseDto>.Failure(result.Error!);
            return Result<TransactionResponseDto>.Success(result.Value!.ToDto());
        }

        public async Task<Result> AddAsync(TransactionCreateDto dto)
        {
            try
            {
                var type = dto.Type == 1
                    ? TransactionType.Income
                    : TransactionType.Expense;

                var transaction = Transaction.Create(
                    dto.Title,
                    dto.Description ?? "",
                    dto.Amount,
                    type,
                    dto.Date,
                    dto.UserId
                );
                await _repository.AddAsync(transaction);
                return Result.Success();
            }
            catch (Exception)
            {
                return Result.Failure(TrasactionErrors.NotCreated);
            }
        }

        public async Task<Result> UpdateAsync(Guid id, TransactionCreateDto dto)
        {
            try
            {
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                    return Result.Failure(TrasactionErrors.NotExists);

                var type = dto.Type == 1
                    ? TransactionType.Income
                    : TransactionType.Expense;

                existing.Update(
                    dto.Title,
                    dto.Description ?? "",
                    dto.Amount,
                    type,
                    dto.Date,
                    dto.IsRecurring
                );
                await _repository.UpdateAsync(existing);
                return Result.Success();
            }
            catch (Exception)
            {
                return Result.Failure(TrasactionErrors.NotCreated);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        private async Task<Result<IEnumerable<Transaction>>> FindTransactionByUserAsync(Guid id)
        {
            try
            {
                var transaction = await _repository.GetAllAsync(id);
                if (transaction is null)
                    return Result<IEnumerable<Transaction>>.Failure(TrasactionErrors.NotExists);
                return Result<IEnumerable<Transaction>>.Success(transaction);
            } catch (Exception ex)
            {
                throw new Exception("Erro ao buscar transações: " + ex.Message);
            }
        }

        private async Task<Result<Transaction>> FindTransactionByIdAsync(Guid id)
        {
            try
            {
                var transaction = await _repository.GetByIdAsync(id);
                if (transaction is null)
                    return Result<Transaction>.Failure(TrasactionErrors.NotExists);
                return Result<Transaction>.Success(transaction);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar transação: " + ex.Message);
            }
        }
    }
}
