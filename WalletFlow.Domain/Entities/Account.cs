using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.Entities;

public sealed class Account
{
    private Account()
    {
    }

    private Account(Guid id, User user, string name, AccountType type, decimal openingBalance)
    {
        Id = id;
        UserId = user.Id;
        User = user;
        Name = name;
        Type = type;
        Balance = openingBalance;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;
    public string Name { get; private set; } = string.Empty;
    public AccountType Type { get; private set; }
    public decimal Balance { get; private set; }
    public bool IsActive { get; private set; }

    public static Account Create(User user, string name, AccountType type, decimal openingBalance)
    {
        if (user is null)
            throw new DomainException(new DomainError.ValidationError("Usuário inválido."));
        Validate(name, type, openingBalance);
        return new Account(Guid.NewGuid(), user, name.Trim(), type, openingBalance);
    }

    public void Update(string name, AccountType type)
    {
        Validate(name, type, Balance);
        Name = name.Trim();
        Type = type;
    }

    public void Deactivate() => IsActive = false;

    private static void Validate(string name, AccountType type, decimal openingBalance)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
            throw new DomainException(new DomainError.ValidationError("O nome da conta deve conter entre 1 e 100 caracteres."));
        if (!Enum.IsDefined(type))
            throw new DomainException(new DomainError.ValidationError("Tipo de conta inválido."));
        if (openingBalance < 0 || openingBalance > 9999999999999999.99m ||
            decimal.Round(openingBalance, 2) != openingBalance)
            throw new DomainException(new DomainError.ValidationError("O saldo inicial deve ser positivo e compatível com a precisão monetária."));
    }
}
