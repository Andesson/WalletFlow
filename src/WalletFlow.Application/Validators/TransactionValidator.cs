using FluentValidation;
using WalletFlow.Application.Services.Transactions.DTO;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Application.Validators
{
    public class TransactionValidator : AbstractValidator<TransactionCreateDto>
    {
        public TransactionValidator()
        {
            RuleFor(x => x.Date)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage(TrasactionErrors.ReleaseDateFuture.Message);
        }
    }
}
