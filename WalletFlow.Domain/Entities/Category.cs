using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.Entities;

public sealed class Category
{
    private Category()
    {
    }

    private Category(Guid id, Guid? userId, string name, string code, TransactionType type,
        Guid? parentCategoryId, bool isSystem)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Code = code;
        Type = type;
        ParentCategoryId = parentCategoryId;
        IsSystem = isSystem;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public Guid Id { get; private set; }
    public Guid? UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;
    public TransactionType Type { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public bool IsSystem { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static Category Create(Guid userId, string name, TransactionType type) =>
        CreatePersonalized(userId, name, type, null);

    public static Category CreatePersonalized(Guid userId, string name, TransactionType type, Guid? parentCategoryId)
    {
        if (userId == Guid.Empty)
            throw new DomainException(FinancialErrors.InvalidUser);
        Validate(name, type);
        if (parentCategoryId == Guid.Empty)
            throw new DomainException(FinancialErrors.InvalidCategoryParent);
        var code = "user-" + Guid.NewGuid().ToString("N");
        return new Category(Guid.NewGuid(), userId, name.Trim(), code, type, parentCategoryId, false);
    }

    public static Category CreateSystem(string code, string name, TransactionType type, Guid? parentCategoryId = null)
    {
        Validate(code, name, type);
        return new Category(Guid.NewGuid(), null, name.Trim(), code.Trim(), type, parentCategoryId, true);
    }

    public void Update(string name, TransactionType type, Guid? parentCategoryId = null)
    {
        if (IsSystem)
            throw new DomainException(FinancialErrors.CategoryGlobalMutation);
        Validate(name, type);
        if (parentCategoryId == Id)
            throw new DomainException(FinancialErrors.CategorySelfReference);
        Name = name.Trim();
        Type = type;
        ParentCategoryId = parentCategoryId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (IsSystem)
            throw new DomainException(FinancialErrors.CategoryGlobalMutation);
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(string name, TransactionType type)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
            throw new DomainException(FinancialErrors.InvalidCategoryName);
        if (!Enum.IsDefined(type))
            throw new DomainException(FinancialErrors.InvalidTransactionType);
    }

    private static void Validate(string code, string name, TransactionType type)
    {
        Validate(name, type);
        if (string.IsNullOrWhiteSpace(code) || code.Trim().Length > 100)
            throw new DomainException(FinancialErrors.InvalidCategoryCode);
    }
}
