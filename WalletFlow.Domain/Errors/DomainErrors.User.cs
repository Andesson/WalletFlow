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
        public static readonly UserErrors InvalidPassword =
            new("User.InvalidPassword", "Senha inválida.");
        public static readonly UserErrors EmptyPassword =
            new("User.EmptyPassword", "Senha não pode ser vazia.");
        public static readonly UserErrors EmailAlreadyExists =
            new("User.EmailAlreadyExists", "Já existe um usuário cadastrado com este e-mail.");
        public static readonly UserErrors InvalidName =
            new("User.InvalidName", "O nome deve conter no máximo 200 caracteres.");
    }
}
