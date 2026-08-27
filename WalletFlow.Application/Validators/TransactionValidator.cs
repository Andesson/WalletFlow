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
