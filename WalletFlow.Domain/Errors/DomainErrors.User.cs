namespace WalletFlow.Domain.Errors
{
    public sealed class UserErrors : DomainError
    {
        private UserErrors(string code, string message)
            : base(code, message) { }
        public static readonly UserErrors NotExists =
            new("User.NotExists", "O usuário não existe.");
        public static readonly UserErrors NotCreated =
            new("User.NotCreated", "Erro ao salvar Usuário");
        public static readonly UserErrors InvalidEmail =
            new("User.InvalidEmail", "Email inválido.");
        public static readonly UserErrors EmptyEmail =
            new("User.EmptyEmail", "Email não pode ser vazio.");
        public static readonly UserErrors InvalidPassword =
            new("User.InvalidPassword", "Senha inválida."); 
        public static readonly UserErrors EmptyPassword =
            new("User.EmptyPassword", "Senha não pode ser vazia."); 
    }
}
