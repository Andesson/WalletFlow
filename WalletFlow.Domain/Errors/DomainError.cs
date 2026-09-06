namespace WalletFlow.Domain.Errors
{
    public class DomainError
    {
        public string Code { get; }
        public string Message { get; }

        protected DomainError(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public override string ToString() => $"{Code}: {Message}";

        public sealed class ValidationError : DomainError
        {
            public ValidationError(string message)
                : base("ValidationError", message) { }
        }
    }
}
