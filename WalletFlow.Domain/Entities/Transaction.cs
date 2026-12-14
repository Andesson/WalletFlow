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
        Validate(title, amount, type, userId, accountId, categoryId);
        ValidateDescription(description);
        return new Transaction
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Amount = amount,
            Type = type,
            Date = date,
            UserId = userId,
            AccountId = accountId,
            CategoryId = categoryId,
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
        AccountId = accountId;
        CategoryId = categoryId;
        IsRecurring = isRecurring;
    }

    public void Delete() => IsDeleted = true;

    private static void Validate(string title, decimal amount, TransactionType type,
        Guid userId, Guid accountId, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 150)
            throw new DomainException(new DomainError.ValidationError("O título da transação deve conter entre 1 e 150 caracteres."));
        if (amount <= 0 || amount > 9999999999999999.99m || decimal.Round(amount, 2) != amount)
            throw new DomainException(new DomainError.ValidationError("O valor da transação deve ser maior que zero e compatível com a precisão monetária."));
        if (!Enum.IsDefined(type))
            throw new DomainException(new DomainError.ValidationError("Tipo de transação inválido."));
        if (userId == Guid.Empty || accountId == Guid.Empty || categoryId == Guid.Empty)
            throw new DomainException(new DomainError.ValidationError("Usuário, conta e categoria são obrigatórios."));
    }

    private static void ValidateDescription(string? description)
    {
        if (description?.Length > 500)
            throw new DomainException(new DomainError.ValidationError("A descrição deve conter no máximo 500 caracteres."));
    }
}
