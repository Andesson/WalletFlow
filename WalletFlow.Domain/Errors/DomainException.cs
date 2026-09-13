namespace WalletFlow.Domain.Errors;

public sealed class DomainException : Exception
{
    public DomainError Error { get; }

    public DomainException(DomainError error) : base(error.Message) => Error = error;
}
