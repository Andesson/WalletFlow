using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Domain.Aggregates;

public sealed class Account
{
    protected Account()
    {
    }

    private Account(
        Guid id,
        Guid userId,
        string name,
        AccountType type,
        Money initialBalance)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Type = type;
        InitialBalance = initialBalance;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public AccountType Type { get; private set; }

    public Money InitialBalance { get; private set; } = default!;

    public static Account Create(
        Guid userId,
        string name,
        AccountType type,
        Money initialBalance)
    {
        if (userId == Guid.Empty)
            throw new DomainException(AccountErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(AccountErrors.InvalidName);

        if (!Enum.IsDefined(type))
            throw new DomainException(AccountErrors.InvalidType);

        return new Account(
            Guid.NewGuid(),
            userId,
            name.Trim(),
            type,
            initialBalance);
    }
}
