using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Domain;

public sealed class UserTests
{
    [Fact]
    public void Create_WithValidValues_StoresProfileAndHash()
    {
        var email = Email.Create("alice@example.com");
        var hash = PasswordHash.Create("bcrypt-hash");

        var user = User.Create(" Alice ", email, hash);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("Alice", user.Name);
        Assert.Equal(email, user.Email);
        Assert.Same(hash, user.PasswordHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ThrowsDomainValidation(string name)
    {
        var exception = Assert.Throws<DomainException>(() => User.Create(
            name,
            Email.Create("alice@example.com"),
            PasswordHash.Create("hash")));

        Assert.Equal("EMPTY_VALUE", exception.Error.Code);
    }

    [Fact]
    public void UpdateProfile_ChangesOnlyAllowedProfileFields()
    {
        var user = CreateUser();
        var passwordHash = user.PasswordHash;

        user.UpdateProfile("Alice Smith", Email.Create("alice.smith@example.com"));

        Assert.Equal("Alice Smith", user.Name);
        Assert.Equal("alice.smith@example.com", user.Email.Value);
        Assert.Same(passwordHash, user.PasswordHash);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
}
