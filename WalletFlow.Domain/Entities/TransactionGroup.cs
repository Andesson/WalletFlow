using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.Entities;

public sealed class TransactionGroup
{
    private TransactionGroup()
    {
    }

    private TransactionGroup(Guid id, Guid userId, string name, string? description,
        DateTime? startDate, DateTime? endDate)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime? StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static TransactionGroup Create(Guid userId, string name, string? description,
        DateTime? startDate, DateTime? endDate)
    {
        if (userId == Guid.Empty)
            throw new DomainException(FinancialErrors.InvalidUser);
        Validate(name, description, startDate, endDate);
        return new TransactionGroup(Guid.NewGuid(), userId, name.Trim(), description?.Trim(), startDate, endDate);
    }

    public void Update(string name, string? description, DateTime? startDate, DateTime? endDate)
    {
        if (!IsActive)
            throw new DomainException(FinancialErrors.TransactionGroupInactive);
        Validate(name, description, startDate, endDate);
        Name = name.Trim();
        Description = description?.Trim();
        StartDate = startDate;
        EndDate = endDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(string name, string? description, DateTime? startDate, DateTime? endDate)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            throw new DomainException(FinancialErrors.InvalidTransactionGroupName);
        if (description?.Length > 500)
            throw new DomainException(FinancialErrors.InvalidTransactionGroupDescription);
        if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            throw new DomainException(FinancialErrors.TransactionGroupInvalidPeriod);
    }
}
