using Moq;
using WalletFlow.Application.Features.Categories;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.UnitTests.Application;

public sealed class CategoryHierarchyHandlerTests
{
    [Fact]
    public async Task CreateCategory_WithMatchingParentTypePersistsTheHierarchy()
    {
        var userId = Guid.NewGuid();
        var parent = Category.CreatePersonalized(userId, "Travel", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(parent.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(parent);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new CreateCategoryHandler(CurrentUser(userId).Object, categories.Object, unitOfWork.Object);

        var response = await handler.Handle(new CreateCategoryCommand("Transit", (int)TransactionType.Expense,
            parent.Id), CancellationToken.None);

        Assert.Equal(parent.Id, response.ParentCategoryId);
        Assert.Equal(userId, response.UserId);
        Assert.Equal(TransactionType.Expense, response.Type);
        categories.Verify(repository => repository.AddAsync(
            It.Is<Category>(category => category.ParentCategoryId == parent.Id), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateCategory_ValidatesAnAvailableAncestorChainAndCommits()
    {
        var userId = Guid.NewGuid();
        var grandparent = Category.CreatePersonalized(userId, "Root", TransactionType.Expense, null);
        var parent = Category.CreatePersonalized(userId, "Parent", TransactionType.Expense, grandparent.Id);
        var category = Category.CreatePersonalized(userId, "Leaf", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        categories.Setup(repository => repository.GetAvailableByIdAsync(parent.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(parent);
        categories.Setup(repository => repository.GetAvailableAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { category, parent, grandparent });
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            Mock.Of<ITransactionRepository>(), unitOfWork.Object);

        var response = await handler.Handle(new UpdateCategoryCommand(category.Id, "Updated",
            (int)TransactionType.Expense, parent.Id), CancellationToken.None);

        Assert.Equal(parent.Id, category.ParentCategoryId);
        Assert.Equal("Updated", response.Name);
        categories.Verify(repository => repository.GetAvailableAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateCategory_StopsAtParentNotIncludedInAvailableHierarchy()
    {
        var userId = Guid.NewGuid();
        var missingAncestorId = Guid.NewGuid();
        var parent = Category.CreatePersonalized(userId, "Parent", TransactionType.Expense, missingAncestorId);
        var category = Category.CreatePersonalized(userId, "Leaf", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        categories.Setup(repository => repository.GetAvailableByIdAsync(parent.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(parent);
        categories.Setup(repository => repository.GetAvailableAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { category, parent });
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>());

        var response = await handler.Handle(new UpdateCategoryCommand(category.Id, "Leaf",
            (int)TransactionType.Expense, parent.Id), CancellationToken.None);

        Assert.Equal(parent.Id, response.ParentCategoryId);
    }

    [Fact]
    public async Task UpdateCategory_RejectsInactiveCategoryAndMismatchedParent()
    {
        var userId = Guid.NewGuid();
        var inactive = Category.CreatePersonalized(userId, "Inactive", TransactionType.Expense, null);
        inactive.Deactivate();
        var inactiveRepository = new Mock<ICategoryRepository>();
        inactiveRepository.Setup(repository => repository.GetOwnedAsync(inactive.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inactive);
        var inactiveException = await Assert.ThrowsAsync<DomainException>(() => new UpdateCategoryHandler(
                CurrentUser(userId).Object, inactiveRepository.Object, Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>())
            .Handle(new UpdateCategoryCommand(inactive.Id, "Changed", (int)TransactionType.Expense), CancellationToken.None));

        var category = Category.CreatePersonalized(userId, "Expense", TransactionType.Expense, null);
        var incomeParent = Category.CreatePersonalized(userId, "Income", TransactionType.Income, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        categories.Setup(repository => repository.GetAvailableByIdAsync(incomeParent.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(incomeParent);
        var mismatch = await Assert.ThrowsAsync<DomainException>(() => new UpdateCategoryHandler(
                CurrentUser(userId).Object, categories.Object, Mock.Of<ITransactionRepository>(), Mock.Of<IUnitOfWork>())
            .Handle(new UpdateCategoryCommand(category.Id, "Expense", (int)TransactionType.Expense,
                incomeParent.Id), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryInactive, inactiveException.Error);
        Assert.Same(FinancialErrors.CategoryTypeMismatch, mismatch.Error);
    }

    [Fact]
    public async Task UpdateCategory_RejectsUnavailableParentWithoutCommitting()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Leaf", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        categories.Setup(repository => repository.GetAvailableByIdAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            Mock.Of<ITransactionRepository>(), unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateCategoryCommand(category.Id, "Leaf", (int)TransactionType.Expense, Guid.NewGuid()),
            CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryNotExists, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCategory_RejectsParentChainThatWouldCreateACycle()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Leaf", TransactionType.Expense, null);
        var parent = Category.CreatePersonalized(userId, "Parent", TransactionType.Expense, category.Id);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        categories.Setup(repository => repository.GetAvailableByIdAsync(parent.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(parent);
        categories.Setup(repository => repository.GetAvailableAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { category, parent });
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            Mock.Of<ITransactionRepository>(), unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateCategoryCommand(category.Id, "Leaf", (int)TransactionType.Expense, parent.Id),
            CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryHierarchyCycle, exception.Error);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCategory_AllowsTypeChangeWhenNoTransactionsExist()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Old", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        var transactions = new Mock<ITransactionRepository>();
        transactions.Setup(repository => repository.HasCategoryTransactionsAsync(category.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCategoryHandler(CurrentUser(userId).Object, categories.Object,
            transactions.Object, unitOfWork.Object);

        var response = await handler.Handle(new UpdateCategoryCommand(category.Id, "Income",
            (int)TransactionType.Income), CancellationToken.None);

        Assert.Equal(TransactionType.Income, response.Type);
        transactions.Verify(repository => repository.HasCategoryTransactionsAsync(category.Id, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task GetCategory_ReturnsAvailableCategory()
    {
        var userId = Guid.NewGuid();
        var category = Category.CreatePersonalized(userId, "Travel", TransactionType.Expense, null);
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(category.Id, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);
        var handler = new GetCategoryHandler(CurrentUser(userId).Object, categories.Object);

        var response = await handler.Handle(new GetCategoryQuery(category.Id), CancellationToken.None);

        Assert.Equal(category.Id, response.Id);
        Assert.Equal(category.Name, response.Name);
        Assert.Equal(category.UserId, response.UserId);
    }

    [Fact]
    public async Task GetCategory_WhenUnavailable_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetAvailableByIdAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        var handler = new GetCategoryHandler(CurrentUser(userId).Object, categories.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            handler.Handle(new GetCategoryQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryNotExists, exception.Error);
    }

    [Fact]
    public async Task DeleteCategory_WhenNotOwned_ThrowsNotFound()
    {
        var userId = Guid.NewGuid();
        var categories = new Mock<ICategoryRepository>();
        categories.Setup(repository => repository.GetOwnedAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        var exception = await Assert.ThrowsAsync<DomainException>(() => new DeleteCategoryHandler(
                CurrentUser(userId).Object, categories.Object, Mock.Of<IUnitOfWork>())
            .Handle(new DeleteCategoryCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Same(FinancialErrors.CategoryNotExists, exception.Error);
    }

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }
}
