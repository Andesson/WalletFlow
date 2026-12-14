using WalletFlow.Domain.Aggregates;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Guads;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Domain;

public sealed class GuardAndValueObjectBoundaryTests
{
    [Fact]
    public void Guards_ReportTheParameterAndExpectedErrorCode()
    {
        var nullError = Assert.Throws<DomainException>(() => Guards.AgainstNull(null, "user"));
        var emptyError = Assert.Throws<DomainException>(() => Guards.AgainstNullOrWhiteSpace("  ", "name"));

        Assert.Equal("NULL_VALUE", nullError.Error.Code);
        Assert.Equal("O valor de user não pode ser nulo.", nullError.Message);
        Assert.Equal("EMPTY_VALUE", emptyError.Error.Code);
        Assert.Equal("O valor de name não pode ser vazio.", emptyError.Message);
        Guards.AgainstNull(new object(), "present");
        Guards.AgainstNullOrWhiteSpace("valid", "name");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Email_RejectsNullOrWhitespace(string? value)
    {
        var exception = Assert.Throws<DomainException>(() => Email.Create(value!));

        Assert.Equal("EMPTY_VALUE", exception.Error.Code);
    }

    [Theory]
    [InlineData("missing-separator")]
    [InlineData("x@y" + "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    public void Email_RejectsMalformedOrOverlongValues(string value)
    {
        var exception = Assert.Throws<DomainException>(() => Email.Create(value));

        Assert.Same(UserErrors.InvalidEmail, exception.Error);
    }

    [Fact]
    public void Email_PreservesValueAndUsesValueEquality()
    {
        var left = Email.Create("user@example.com");
        var right = Email.Create("user@example.com");

        Assert.Equal("user@example.com", left.Value);
        Assert.Equal(left, right);
        Assert.Equal("user@example.com", (string)left);
        Assert.Equal("user@example.com", left.ToString());
    }

    [Fact]
    public void PasswordHash_RejectsBlankAndPreservesValue()
    {
        var exception = Assert.Throws<DomainException>(() => PasswordHash.Create(" "));
        var hash = PasswordHash.Create("encoded-hash");

        Assert.Equal("EMPTY_VALUE", exception.Error.Code);
        Assert.Equal("encoded-hash", hash.Value);
        Assert.Equal("encoded-hash", hash.ToString());
        Assert.Equal("encoded-hash", (string)hash);
    }

    [Fact]
    public void Money_RoundsToTwoPlacesUsingBankersRounding()
    {
        var roundsDown = Money.Create(12.345m, " usd ");
        var roundsUp = Money.Create(12.355m, " usd ");

        Assert.Equal(12.34m, roundsDown.Amount);
        Assert.Equal(12.36m, roundsUp.Amount);
        Assert.Equal("USD", roundsDown.Currency);
    }

    [Fact]
    public void Money_UsesAmountAndCurrencyForEqualityAndHashCode()
    {
        var first = Money.Create(10m, "EUR");
        var same = Money.Create(10.00m, "eur");
        var differentCurrency = Money.Create(10m, "USD");

        Assert.Equal(first, same);
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
        Assert.NotEqual(first, differentCurrency);
        Assert.False(first.Equals(null));
        Assert.False(first.Equals("10 EUR"));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000000000000.00)]
    public void Money_RejectsAmountsOutsideSupportedRange(decimal amount)
    {
        var exception = Assert.Throws<DomainException>(() => Money.Create(amount, "USD"));

        Assert.Same(AccountErrors.InvalidInitialBalance, exception.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("XYZ")]
    [InlineData("usdollars")]
    public void Money_RejectsUnsupportedCurrency(string? currency)
    {
        var exception = Assert.Throws<DomainException>(() => Money.Create(0m, currency));

        Assert.Same(AccountErrors.InvalidCurrency, exception.Error);
    }

    [Fact]
    public void DomainErrors_ExposeTheirStableCodesMessagesAndExceptionFormatting()
    {
        Assert.Equal("UNAUTHORIZED", AccountErrors.Unauthorized.Code);
        Assert.Equal("Usuário não autenticado.", AccountErrors.Unauthorized.Message);
        Assert.Equal("Account.NotExists", FinancialErrors.AccountNotExists.Code);
        Assert.Equal("A conta não existe.", FinancialErrors.AccountNotExists.Message);
        Assert.Equal("Transaction.DateInFuture", TransactionErrors.ReleaseDateFuture.Code);
        Assert.Equal("A data da transação não pode estar no futuro.", TransactionErrors.ReleaseDateFuture.Message);
        Assert.Equal("Auth.InvalidCredentials", AuthErrors.INVALID_CREDENTIALS.Code);
        Assert.Equal("E-mail ou senha inválidos.", AuthErrors.INVALID_CREDENTIALS.Message);
        Assert.Equal("EMPTY_VALUE", GuardErrors.EMPTY_VALUE("field").Code);

        var validation = new DomainError.ValidationError("invalid input");
        var exception = new DomainException(validation);
        Assert.Equal("ValidationError", validation.Code);
        Assert.Equal("invalid input", exception.Message);
        Assert.Same(validation, exception.Error);
        Assert.Equal("ValidationError: invalid input", validation.ToString());
    }

    [Fact]
    public void AggregateAccount_ValidatesIdentityNameAndType()
    {
        var userId = Guid.NewGuid();
        var account = WalletFlow.Domain.Aggregates.Account.Create(userId, "  Savings  ",
            AccountType.Savings, Money.Create(25m, "USD"));

        Assert.Equal(userId, account.UserId);
        Assert.Equal("Savings", account.Name);
        Assert.Equal(25m, account.InitialBalance.Amount);

        var emptyUser = Assert.Throws<DomainException>(() => WalletFlow.Domain.Aggregates.Account.Create(
            Guid.Empty, "Savings", AccountType.Savings, Money.Create(0m, "USD")));
        var blankName = Assert.Throws<DomainException>(() => WalletFlow.Domain.Aggregates.Account.Create(
            userId, " ", AccountType.Savings, Money.Create(0m, "USD")));
        var invalidType = Assert.Throws<DomainException>(() => WalletFlow.Domain.Aggregates.Account.Create(
            userId, "Savings", (AccountType)99, Money.Create(0m, "USD")));

        Assert.Same(AccountErrors.Unauthorized, emptyUser.Error);
        Assert.Same(AccountErrors.InvalidName, blankName.Error);
        Assert.Same(AccountErrors.InvalidType, invalidType.Error);
    }

    [Fact]
    public void User_UpdateProfileTrimsNameAndRejectsMissingOrOverlongNames()
    {
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
        user.UpdateProfile("  Alicia  ", Email.Create("alicia@example.com"));

        Assert.Equal("Alicia", user.Name);
        Assert.Equal("alicia@example.com", user.Email.Value);

        var blank = Assert.Throws<DomainException>(() => user.UpdateProfile("  ", user.Email));
        var tooLong = Assert.Throws<DomainException>(() => user.UpdateProfile(new string('a', 201), user.Email));
        var nullEmail = Assert.Throws<DomainException>(() => user.UpdateProfile("Valid", null!));

        Assert.Equal("EMPTY_VALUE", blank.Error.Code);
        Assert.Same(UserErrors.InvalidName, tooLong.Error);
        Assert.Equal("NULL_VALUE", nullEmail.Error.Code);
    }
}
