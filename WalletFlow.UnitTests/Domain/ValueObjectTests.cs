using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Domain;

public sealed class ValueObjectTests
{
    [Fact]
    public void Email_CreatePreservesInputValue()
    {
        var email = Email.Create("  alice@example.com  ");

        Assert.Equal("  alice@example.com  ", email.Value);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("this-email-address-is-longer-than-two-hundred-characters-xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx@example.com")]
    public void Email_CreateMalformedOrLongValue_ThrowsEmailDomainError(string value)
    {
        var exception = Assert.Throws<DomainException>(() => Email.Create(value));

        Assert.Equal("User.InvalidEmail", exception.Error.Code);
    }

    [Fact]
    public void Email_CreateEmptyValue_ThrowsGuardDomainError()
    {
        var exception = Assert.Throws<DomainException>(() => Email.Create(string.Empty));

        Assert.Equal("EMPTY_VALUE", exception.Error.Code);
    }

    [Fact]
    public void PasswordHash_CreatePreservesNonEmptyHash()
    {
        var hash = PasswordHash.Create("bcrypt-hash");

        Assert.Equal("bcrypt-hash", hash.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void PasswordHash_CreateEmptyValue_ThrowsGuardDomainError(string value)
    {
        var exception = Assert.Throws<DomainException>(() => PasswordHash.Create(value));

        Assert.Equal("EMPTY_VALUE", exception.Error.Code);
    }

    [Fact]
    public void User_CreateRejectsNullPasswordHash()
    {
        var exception = Assert.Throws<DomainException>(() => User.Create(
            "Alice",
            Email.Create("alice@example.com"),
            null!));

        Assert.Equal("NULL_VALUE", exception.Error.Code);
    }
}
