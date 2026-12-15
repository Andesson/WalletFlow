using Moq;
using WalletFlow.Application.Features.Users;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.UnitTests.Application;

public sealed class UserProfileHandlerEdgeTests
{
    [Fact]
    public async Task UpdateCurrentUser_AllowsKeepingTheCurrentEmail()
    {
        var user = User.Create("Alice", Email.Create("same@example.com"), PasswordHash.Create("hash"));
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        users.Setup(repository => repository.GetByEmailAsync(It.Is<Email>(email => email.Value == user.Email.Value),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCurrentUserHandler(CurrentUser(user.Id).Object, users.Object, unitOfWork.Object);

        var response = await handler.Handle(new UpdateCurrentUserCommand("Alicia", "same@example.com"), CancellationToken.None);

        Assert.Equal("Alicia", response.Name);
        Assert.Equal("same@example.com", response.Email);
        unitOfWork.Verify(work => work.CommitAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateCurrentUser_WhenUserIsMissing_ThrowsNotFoundWithoutLookingUpEmail()
    {
        var userId = Guid.NewGuid();
        var users = new Mock<IUserRepository>();
        users.Setup(repository => repository.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new UpdateCurrentUserHandler(CurrentUser(userId).Object, users.Object, unitOfWork.Object);

        var exception = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateCurrentUserCommand("Alicia", "new@example.com"), CancellationToken.None));

        Assert.Same(UserErrors.NotExists, exception.Error);
        users.Verify(repository => repository.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWork.Verify(work => work.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<ICurrentUserService> CurrentUser(Guid userId)
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(service => service.UserId).Returns(userId);
        return currentUser;
    }
}
