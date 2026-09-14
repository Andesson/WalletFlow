namespace WalletFlow.Domain.Entities;

public sealed class Account
{
    protected Account()
    {
    }

    private Account(
        Guid id,
        User userId,
        decimal balance)
    {
        Id = id;
        UserId = userId;
        Balance = balance;
    }

    public Guid Id { get; private set; }

    public User UserId { get; private set; }

    public decimal Balance { get; private set; }

    public static Account Create(
        User userId,
        decimal balance)
    {
        return new Account(
            Guid.NewGuid(),
            userId,
            balance);
    }
}