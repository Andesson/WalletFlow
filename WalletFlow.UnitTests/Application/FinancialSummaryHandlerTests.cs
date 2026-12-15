using Moq;
using WalletFlow.Application.Features.Financial;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class FinancialSummaryHandlerTests
{
    [Fact]
    public async Task Handle_CalculatesSummaryOnlyForAuthenticatedUser()
    {
        var userId = Guid.NewGuid();
        var account = Account.Create(CreateUser(), "Main", AccountType.Checking, 100m);
        var transaction = Transaction.Create("Pay", null, 30m, TransactionType.Income,
            new DateTime(2026, 12, 5), userId, account.Id, Guid.NewGuid());
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(x => x.UserId).Returns(userId);
        var transactions = new Mock<ITransactionRepository>();
        transactions.SetupSequence(x => x.GetForUserAsync(userId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { transaction })
            .ReturnsAsync(new[] { transaction });
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { account });
        var handler = new FinancialSummaryHandler(currentUser.Object, accounts.Object, transactions.Object);

        var summary = await handler.Handle(new FinancialSummaryQuery(null, null), CancellationToken.None);

        Assert.Equal(30m, summary.Income);
        Assert.Equal(0m, summary.Expenses);
        Assert.Equal(30m, summary.PeriodBalance);
        Assert.Equal(130m, summary.ConsolidatedBalance);
        accounts.Verify(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static User CreateUser() =>
        User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));
}
