using Moq;
using WalletFlow.Application.Commands;
using WalletFlow.Application.Handlers;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Application.Interfaces.Services;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class AuthenticationHandlerFailureTests
{
    [Fact]
    public async Task Login_WithIncorrectPasswordReturnsSameGenericCredentialError()
    {
        var user = User.Create("Alice", Email.Create("alice-auth@example.com"), PasswordHash.Create("stored-hash"));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var passwordHasher = new Mock<IPasswordHasher>();
        passwordHasher.Setup(hasher => hasher.Verify("wrong-password", user.PasswordHash)).Returns(false);
        var tokenService = new Mock<ITokenService>(MockBehavior.Strict);
        var handler = new AuthCommandHandler(users.Object, passwordHasher.Object, tokenService.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new AuthCommand("alice-auth@example.com", "wrong-password"), CancellationToken.None));

        Assert.Same(AuthErrors.INVALID_CREDENTIALS, exception.Error);
        tokenService.Verify(service => service.Generate(It.IsAny<User>()), Times.Never);
    }
}
