using Moq;
using WalletFlow.Application.Features.Accounts;
using WalletFlow.Application.Features.Categories;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class AccountAndCategoryHandlerTests
{
    [Fact]
    public async Task CreateAccount_UsesCurrentUserAndCommits()
    {
        var userId = Guid.NewGuid();
        var user = CreateUser();
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(userId);
        var users = new Mock<IUserRepository>();
        users.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var accounts = new Mock<IAccountRepository>();
        Account? persisted = null;
        accounts.Setup(x => x.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()))
            .Callback<Account, CancellationToken>((account, _) => persisted = account)
            .Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateAccountHandler(currentUser.Object, users.Object, accounts.Object, unitOfWork.Object);

        var result = await handler.Handle(new CreateAccountCommand("Wallet", (int)AccountType.Wallet, 20m), CancellationToken.None);

        Assert.Equal("Wallet", result.Name);
        Assert.NotNull(persisted);
        Assert.Equal(user.Id, persisted.UserId);
        accounts.Verify(x => x.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAccount_OtherUsersResourceIsNotFoundAndNeverCommitted()
    {
        var userId = Guid.NewGuid();
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(userId);
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateAccountHandler(currentUser.Object, accounts.Object,
            Mock.Of<ITransactionRepository>(), unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateAccountCommand(Guid.NewGuid(), "Changed", (int)AccountType.Checking), CancellationToken.None));

        Assert.Same(FinancialErrors.AccountNotExists, exception.Error);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateCategory_AssignsAuthenticatedOwnerAndPersists()
    {
        var ownerId = Guid.NewGuid();
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(ownerId);
        var categories = new Mock<ICategoryRepository>();
        Category? persisted = null;
        categories.Setup(x => x.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
            .Callback<Category, CancellationToken>((category, _) => persisted = category)
            .Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateCategoryHandler(currentUser.Object, categories.Object, unitOfWork.Object);

        var response = await handler.Handle(new CreateCategoryCommand("Food", (int)TransactionType.Expense), CancellationToken.None);

        Assert.Equal(ownerId, persisted!.UserId);
        Assert.Equal("Food", response.Name);
        unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
}
