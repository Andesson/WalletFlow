using Moq;
using WalletFlow.Application;
using WalletFlow.Application.Commands;
using WalletFlow.Application.Handlers;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Application.Interfaces.Services;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class CreateUserAndLoginHandlerTests
{
    [Fact]
    public async Task CreateUser_HashesPasswordAddsUserThenCommitsAndPassesCancellation()
    {
        var userId = Guid.NewGuid();
        using var cts = new CancellationTokenSource();
        var repository = new Mock<IUserRepository>(MockBehavior.Strict);
        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);
        var hasher = new Mock<IPasswordHasher>(MockBehavior.Strict);
        repository.Setup(x => x.GetByEmailAsync(It.Is<Email>(email => email.Value == "alice@example.com"), cts.Token))
            .ReturnsAsync((User?)null);
        hasher.Setup(x => x.Hash("correct horse" )).Returns("bcrypt-hash");
        User? added = null;
        repository.Setup(x => x.AddAsync(It.IsAny<User>(), cts.Token))
            .Callback<User, CancellationToken>((user, _) => added = user)
            .Returns(Task.CompletedTask);
        unitOfWork.Setup(x => x.CommitAsync(cts.Token)).Returns(Task.CompletedTask);

        var handler = new CreateUserCommandHandler(repository.Object, unitOfWork.Object, hasher.Object);
        var result = await handler.Handle(new CreateUserCommand("Alice", "alice@example.com", "correct horse"), cts.Token);

        Assert.NotEqual(Guid.Empty, result);
        Assert.NotNull(added);
        Assert.Equal("bcrypt-hash", added.PasswordHash.Value);
        Assert.NotEqual("correct horse", added.PasswordHash.Value);
        repository.VerifyAll();
        hasher.VerifyAll();
        unitOfWork.VerifyAll();
    }

    [Fact]
    public async Task CreateUser_DuplicateEmailThrowsDomainErrorWithoutPersisting()
    {
        var repository = new Mock<IUserRepository>();
        var existing = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
        repository.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);
        var hasher = new Mock<IPasswordHasher>(MockBehavior.Strict);
        var handler = new CreateUserCommandHandler(repository.Object, unitOfWork.Object, hasher.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateUserCommand("Other", "alice@example.com", "password"), CancellationToken.None));

        Assert.Same(UserErrors.EmailAlreadyExists, exception.Error);
        repository.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Login_ValidCredentialsReturnsToken()
    {
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
        var repository = new Mock<IUserRepository>();
        repository.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(x => x.Verify("password", user.PasswordHash)).Returns(true);
        var tokenService = new Mock<ITokenService>();
        tokenService.Setup(x => x.Generate(user)).Returns("jwt-token");

        var response = await new AuthCommandHandler(repository.Object, hasher.Object, tokenService.Object)
            .Handle(new AuthCommand("alice@example.com", "password"), CancellationToken.None);

        Assert.Equal("jwt-token", response.AccessToken);
        tokenService.VerifyAll();
    }

    [Fact]
    public async Task Login_InvalidCredentialsUsesSameDomainError()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        var handler = new AuthCommandHandler(repository.Object, Mock.Of<IPasswordHasher>(), Mock.Of<ITokenService>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new AuthCommand("alice@example.com", "wrong"), CancellationToken.None));

        Assert.Same(AuthErrors.INVALID_CREDENTIALS, exception.Error);
    }
}
