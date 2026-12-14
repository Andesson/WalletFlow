using WalletFlow.Domain.Aggregates;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Domain;

public sealed class AccountTests
{
    [Fact]
    public void Create_Should_Create_Account_With_Opening_Balance()
    {
        var userId = Guid.NewGuid();

        var account = Account.Create(userId, "Conta principal", AccountType.Checking, Money.Create(123.45m, "brl"));

        Assert.Equal(userId, account.UserId);
        Assert.Equal("Conta principal", account.Name);
        Assert.Equal(AccountType.Checking, account.Type);
        Assert.Equal(123.45m, account.InitialBalance.Amount);
        Assert.Equal("BRL", account.InitialBalance.Currency);
    }

    [Theory]
    [InlineData("")]
    [InlineData("XYZ")]
    public void Money_Create_Should_Reject_Invalid_Currency(string currency)
    {
        var exception = Assert.Throws<DomainException>(() => Money.Create(0, currency));

        Assert.Equal(AccountErrors.InvalidCurrency.Code, exception.Error.Code);
    }

    [Fact]
    public void Money_Create_Should_Reject_Negative_Opening_Balance()
    {
        var exception = Assert.Throws<DomainException>(() => Money.Create(-0.01m, "BRL"));

        Assert.Equal(AccountErrors.InvalidInitialBalance.Code, exception.Error.Code);
    }

    [Fact]
    public void Create_Should_Reject_Empty_Account_Name()
    {
        var exception = Assert.Throws<DomainException>(() =>
            Account.Create(Guid.NewGuid(), " ", AccountType.Checking, Money.Create(0, "BRL")));

        Assert.Equal(AccountErrors.InvalidName.Code, exception.Error.Code);
    }
}
