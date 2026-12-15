using System.Diagnostics.CodeAnalysis;
using MediatR;
using WalletFlow.Domain.Enums;

namespace WalletFlow.Application.Features.Categories;

public sealed record CategoryResponse(Guid Id, string Name, string Code, TransactionType Type,
    bool IsActive, bool IsSystem, Guid? ParentCategoryId, Guid? UserId)
{
    public CategoryResponse(Guid id, string name, TransactionType type, bool isActive)
        : this(id, name, string.Empty, type, isActive, false, null, null) { }
}

[ExcludeFromCodeCoverage]
public sealed record CreateCategoryCommand(string Name, int Type, Guid? ParentCategoryId = null) : IRequest<CategoryResponse>;

[ExcludeFromCodeCoverage]
public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryResponse>>;

[ExcludeFromCodeCoverage]
public sealed record GetCategoryQuery(Guid Id) : IRequest<CategoryResponse>;

[ExcludeFromCodeCoverage]
public sealed record UpdateCategoryCommand(Guid Id, string Name, int Type, Guid? ParentCategoryId = null) : IRequest<CategoryResponse>;

[ExcludeFromCodeCoverage]
public sealed record DeleteCategoryCommand(Guid Id) : IRequest;
