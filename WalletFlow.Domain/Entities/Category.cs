using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Domain.Entities;

public sealed class Category
{
    private Category()
    {
    }

    private Category(Guid id, Guid userId, string name, TransactionType type)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Type = type;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public TransactionType Type { get; private set; }
    public bool IsActive { get; private set; }

    public static Category Create(Guid userId, string name, TransactionType type)
    {
        if (userId == Guid.Empty)
            throw new DomainException(new DomainError.ValidationError("Usuário inválido."));
        Validate(name, type);
        return new Category(Guid.NewGuid(), userId, name.Trim(), type);
    }

    public void Update(string name, TransactionType type)
    {
        Validate(name, type);
        Name = name.Trim();
        Type = type;
    }

    public void Deactivate() => IsActive = false;

    private static void Validate(string name, TransactionType type)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
            throw new DomainException(new DomainError.ValidationError("O nome da categoria deve conter entre 1 e 100 caracteres."));
        if (!Enum.IsDefined(type))
            throw new DomainException(new DomainError.ValidationError("Tipo de categoria inválido."));
    }
}
