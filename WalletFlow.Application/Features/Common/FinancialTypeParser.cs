using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Application.Features.Common;

public static class FinancialTypeParser
{
    public static AccountType ParseAccountType(int value) =>
        Parse<AccountType>(value, FinancialErrors.InvalidAccountType);

    public static TransactionType ParseTransactionType(int value) =>
        Parse<TransactionType>(value, FinancialErrors.InvalidTransactionType);

    private static TEnum Parse<TEnum>(int value, DomainError error)
        where TEnum : struct, Enum
    {
        var parsed = (TEnum)Enum.ToObject(typeof(TEnum), value);
        if (!Enum.IsDefined(parsed))
            throw new DomainException(error);
        return parsed;
    }
}
