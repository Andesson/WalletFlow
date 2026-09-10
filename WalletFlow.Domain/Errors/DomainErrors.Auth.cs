namespace WalletFlow.Domain.Errors
{
    public sealed class AuthErrors : DomainError
    {
        public AuthErrors( string code, string message) 
            : base(code, message) {}

        public static readonly AuthErrors INVALID_CREDENTIALS =
            new("Auth.INVALID_CREDENTIALS", "INVALID_CREDENTIALS");
    }
}
    