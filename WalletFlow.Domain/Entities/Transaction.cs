using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.Entities;

public class Transaction
{
    protected Transaction()
    {
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTime Date { get; private set; }
    public DateTime OccurredAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public Guid? GroupId { get; private set; }
    public bool IsRecurring { get; private set; }
    public bool IsDeleted { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;
    public Guid? AccountId { get; private set; }
    public Account? Account { get; private set; }
    public Guid? CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public static Transaction Create(string title, string? description, decimal amount,
        TransactionType type, DateTime date, Guid userId, Guid accountId, Guid categoryId,
        bool isRecurring = false)
    {
        return Create(title, description, amount, type, date, userId, accountId, categoryId, isRecurring, null);
    }

    public static Transaction Create(string title, string? description, decimal amount,
        TransactionType type, DateTime occurredAt, Guid userId, Guid accountId, Guid categoryId,
        bool isRecurring, Guid? groupId)
    {
        Validate(title, amount, type, userId, accountId, categoryId);
        ValidateDescription(description);
        if (occurredAt == default)
            throw new DomainException(TransactionErrors.DateRequired);
        var now = DateTime.UtcNow;
        return new Transaction
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Amount = amount,
            Type = type,
            Date = occurredAt,
            OccurredAt = occurredAt,
            CreatedAt = now,
            UpdatedAt = now,
            UserId = userId,
            AccountId = accountId,
            CategoryId = categoryId,
            GroupId = groupId,
            IsRecurring = isRecurring
        };
    }

    public void Update(string title, string? description, decimal amount, TransactionType type,
        DateTime date, Guid accountId, Guid categoryId, bool isRecurring)
    {
        Validate(title, amount, type, UserId, accountId, categoryId);
        ValidateDescription(description);
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Amount = amount;
        Type = type;
        Date = date;
        OccurredAt = date;
        UpdatedAt = DateTime.UtcNow;
        AccountId = accountId;
        CategoryId = categoryId;
        IsRecurring = isRecurring;
    }

    public void AssignToGroup(Guid groupId)
    {
        if (groupId == Guid.Empty)
            throw new DomainException(FinancialErrors.TransactionGroupNotExists);
        GroupId = groupId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveFromGroup()
    {
        GroupId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(string title, decimal amount, TransactionType type,
        Guid userId, Guid accountId, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 150)
            throw new DomainException(FinancialErrors.InvalidTransactionTitle);
        if (amount <= 0 || amount > 9999999999999999.99m || decimal.Round(amount, 2) != amount)
            throw new DomainException(FinancialErrors.InvalidTransactionAmount);
        if (!Enum.IsDefined(type))
            throw new DomainException(FinancialErrors.InvalidTransactionType);
        if (userId == Guid.Empty || accountId == Guid.Empty || categoryId == Guid.Empty)
            throw new DomainException(FinancialErrors.InvalidTransactionReferences);
    }

    private static void ValidateDescription(string? description)
    {
        if (description?.Length > 500)
            throw new DomainException(FinancialErrors.InvalidTransactionDescription);
    }
}
