namespace WalletFlow.Domain.Errors;

public sealed class GuardErrors : DomainError
{
    private GuardErrors(string code, string message)
            : base(code, message) { }

    public static GuardErrors NULL_VALUE(string parameterName) =>
        new(
            "NULL_VALUE",
            $"O valor de {parameterName} não pode ser nulo.");

    public static GuardErrors EMPTY_VALUE(string parameterName) =>
        new(
            "EMPTY_VALUE",
            $"O valor de {parameterName} não pode ser vazio.");

    public static GuardErrors INVALID_VALUE(string parameterName) =>
        new(
            "INVALID_VALUE",
            $"O valor de {parameterName} é inválido.");
}
