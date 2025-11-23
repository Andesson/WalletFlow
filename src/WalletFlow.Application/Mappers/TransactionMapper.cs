using WalletFlow.Application.Services.Transactions.DTO;
using WalletFlow.Domain.Entities;

namespace WalletFlow.Application.Mappers
{
    public static class TransactionMapper
    {
        public static TransactionResponseDto ToDto(this Transaction transaction) =>
            new TransactionResponseDto
            {
                Title = transaction.Title,
                Description = transaction.Description,
                Amount = transaction.Amount,
                Type = (int)transaction.Type,
                Date = transaction.Date,
                IsRecurring = transaction.IsRecurring
            };
    }
}
