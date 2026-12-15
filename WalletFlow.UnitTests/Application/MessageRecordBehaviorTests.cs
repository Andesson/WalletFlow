using WalletFlow.Application.Features.Categories;
using WalletFlow.Application.Features.Transactions;
using WalletFlow.Domain.Enums;

namespace WalletFlow.UnitTests.Application;

public sealed class MessageRecordBehaviorTests
{
    [Fact]
    public void CategoryResponse_CompatibilityConstructorSetsUnspecifiedContractFields()
    {
        var id = Guid.NewGuid();

        var response = new CategoryResponse(id, "Food", TransactionType.Expense, true);

        Assert.Equal(id, response.Id);
        Assert.Equal("Food", response.Name);
        Assert.Equal(string.Empty, response.Code);
        Assert.Equal(TransactionType.Expense, response.Type);
        Assert.True(response.IsActive);
        Assert.False(response.IsSystem);
        Assert.Null(response.ParentCategoryId);
        Assert.Null(response.UserId);
    }

    [Fact]
    public void TransactionResponse_CompatibilityConstructorUsesDateForAllTimestampFields()
    {
        var id = Guid.NewGuid();
        var date = new DateTime(2026, 12, 14, 10, 30, 0, DateTimeKind.Utc);

        var response = new TransactionResponse(id, "Coffee", "Breakfast", 12m,
            TransactionType.Expense, date, Guid.NewGuid(), Guid.NewGuid(), "Food", false);

        Assert.Equal(id, response.Id);
        Assert.Null(response.GroupId);
        Assert.Equal(date, response.OccurredAt);
        Assert.Equal(date, response.CreatedAt);
        Assert.Equal(date, response.UpdatedAt);
    }
}
