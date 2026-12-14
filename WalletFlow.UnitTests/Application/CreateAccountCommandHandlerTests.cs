using Moq;
using WalletFlow.Application.Commands;
using WalletFlow.Application.Handlers;
using WalletFlow.Application.Validators;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class CreateAccountCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesAccountWithValidatedCurrencyAndCommits()
    {
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var accounts = new Mock<IAccountRepository>();
        Account? created = null;
        accounts.Setup(repository => repository.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()))
            .Callback<Account, CancellationToken>((account, _) => created = account)
            .Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateAccountCommandHandler(users.Object, accounts.Object, unitOfWork.Object);

        var id = await handler.Handle(new CreateAccountCommand(user.Id, "  Savings  ", "savings", "usd", 12.50m),
            CancellationToken.None);

        Assert.NotNull(created);
        Assert.Equal(id, created.Id);
        Assert.Equal(user.Id, created.UserId);
        Assert.Equal("Savings", created.Name);
        Assert.Equal(AccountType.Savings, created.Type);
        Assert.Equal(12.50m, created.Balance);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_RejectsUnknownAccountTypeBeforeReadingUser()
    {
        var users = new Mock<IUserRepository>(MockBehavior.Strict);
        var handler = new CreateAccountCommandHandler(users.Object, Mock.Of<IAccountRepository>(), Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateAccountCommand(Guid.NewGuid(), "Wallet", "999", "USD", 0m), CancellationToken.None));

        Assert.Same(AccountErrors.InvalidType, exception.Error);
    }

    [Fact]
    public async Task Handle_RejectsUnparseableAccountTypeBeforeReadingUser()
    {
        var users = new Mock<IUserRepository>(MockBehavior.Strict);
        var handler = new CreateAccountCommandHandler(users.Object, Mock.Of<IAccountRepository>(), Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateAccountCommand(Guid.NewGuid(), "Wallet", "unsupported", "USD", 0m), CancellationToken.None));

        Assert.Same(AccountErrors.InvalidType, exception.Error);
    }

    [Fact]
    public async Task Handle_RejectsMissingUserWithoutPersisting()
    {
        var userId = Guid.NewGuid();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var accounts = new Mock<IAccountRepository>(MockBehavior.Strict);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateAccountCommandHandler(users.Object, accounts.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateAccountCommand(userId, "Wallet", "Wallet", "USD", 0m), CancellationToken.None));

        Assert.Same(UserErrors.NotExists, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RejectsInvalidCurrencyBeforeAddingAccount()
    {
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var accounts = new Mock<IAccountRepository>(MockBehavior.Strict);
        var handler = new CreateAccountCommandHandler(users.Object, accounts.Object, Mock.Of<IUnitOfWork>());

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateAccountCommand(user.Id, "Wallet", "Wallet", "XXX", 0m), CancellationToken.None));

        Assert.Same(AccountErrors.InvalidCurrency, exception.Error);
    }

    [Fact]
    public void Validator_AcceptsSupportedNameTypeCurrencyAndNonnegativeBalance()
    {
        var validator = new CreateAccountCommandValidator();
        var result = validator.Validate(new CreateAccountCommand(Guid.NewGuid(), "Wallet", "wallet", "USD", 0m));

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validator_RejectsNullAccountTypeWithItsContractCode()
    {
        var validator = new CreateAccountCommandValidator();

        var result = validator.Validate(new CreateAccountCommand(Guid.NewGuid(), "Wallet", null!, "USD", 0m));

        Assert.Contains(result.Errors, error => error.ErrorMessage == "INVALID_ACCOUNT_TYPE");
    }

    [Theory]
    [InlineData("", "Wallet", "USD", 0, "INVALID_ACCOUNT_NAME")]
    [InlineData("Wallet", "unknown", "USD", 0, "INVALID_ACCOUNT_TYPE")]
    [InlineData("Wallet", "Wallet", "", 0, "INVALID_CURRENCY")]
    [InlineData("Wallet", "Wallet", "USD", -1, "INVALID_INITIAL_BALANCE")]
    public void Validator_ReportsTheCorrespondingRuleError(string name, string type, string currency,
        decimal balance, string expectedCode)
    {
        var validator = new CreateAccountCommandValidator();

        var result = validator.Validate(new CreateAccountCommand(Guid.NewGuid(), name, type, currency, balance));

        Assert.Contains(result.Errors, error => error.ErrorMessage == expectedCode);
    }
}
