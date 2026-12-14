using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Application.Features;

public static class FinancialTypeParser
{
    public static AccountType ParseAccountType(int value) =>
        Parse<AccountType>(value, "Tipo de conta inválido.");

    public static TransactionType ParseTransactionType(int value) =>
        Parse<TransactionType>(value, "Tipo de transação inválido.");

    private static TEnum Parse<TEnum>(int value, string errorMessage)
        where TEnum : struct, Enum
    {
        var parsed = (TEnum)Enum.ToObject(typeof(TEnum), value);
        if (!Enum.IsDefined(parsed))
            throw new DomainException(new DomainError.ValidationError(errorMessage));
        return parsed;
    }
}
