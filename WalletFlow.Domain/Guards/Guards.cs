using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.Guads;

public class Guards
{
    public static void AgainstNull(
        object? value,
        string parameterName)
    {
        if (value is null)
            throw new DomainException(GuardErrors.NULL_VALUE(parameterName));
    }

    public static void AgainstNullOrWhiteSpace(
        string? value,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException(GuardErrors.EMPTY_VALUE(parameterName));
    }
}
