namespace WalletFlow.Domain.Entities;

public sealed class Account
{
    protected Account()
    {
    }

    private Account(
        Guid id,
        User user,
        decimal balance)
    {
        Id = id;
        UserId = user.Id;
        User = user;
        Balance = balance;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public User User { get; private set; } = default!;

    public decimal Balance { get; private set; }

    public static Account Create(
        User user,
        decimal balance)
    {
        return new Account(
            Guid.NewGuid(),
            user,
            balance);
    }
}
