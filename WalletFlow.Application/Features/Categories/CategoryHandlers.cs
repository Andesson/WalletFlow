using MediatR;
using WalletFlow.Application.Features.Common;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Features.Categories;

public sealed class CreateCategoryHandler(ICurrentUserService currentUser, ICategoryRepository categories, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCategoryCommand, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var type = FinancialTypeParser.ParseTransactionType(request.Type);
        if (request.ParentCategoryId.HasValue)
        {
            var parent = await categories.GetAvailableByIdAsync(request.ParentCategoryId.Value, currentUser.UserId, ct)
                ?? throw new DomainException(FinancialErrors.CategoryNotExists);
            if (parent.Type != type)
                throw new DomainException(FinancialErrors.CategoryTypeMismatch);
        }
        var category = Category.CreatePersonalized(currentUser.UserId, request.Name, type, request.ParentCategoryId);
        await categories.AddAsync(category, ct);
        await unitOfWork.CommitAsync(ct);
        return ToResponse(category);
    }

    internal static CategoryResponse ToResponse(Category category) =>
        new(category.Id, category.Name, category.Code, category.Type, category.IsActive,
            category.IsSystem, category.ParentCategoryId, category.UserId);
}

public sealed class GetCategoriesHandler(ICurrentUserService currentUser, ICategoryRepository categories)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryResponse>>
{
    public async Task<IReadOnlyList<CategoryResponse>> Handle(GetCategoriesQuery request, CancellationToken ct) =>
        (await categories.GetAvailableAsync(currentUser.UserId, ct))
            .Select(CreateCategoryHandler.ToResponse)
            .ToList();
}

public sealed class GetCategoryHandler(ICurrentUserService currentUser, ICategoryRepository categories)
    : IRequestHandler<GetCategoryQuery, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(GetCategoryQuery request, CancellationToken ct)
    {
        var category = await categories.GetAvailableByIdAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.CategoryNotExists);
        return CreateCategoryHandler.ToResponse(category);
    }
}

public sealed class UpdateCategoryHandler(
    ICurrentUserService currentUser,
    ICategoryRepository categories,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateCategoryCommand, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(UpdateCategoryCommand request, CancellationToken ct)
    {
        var category = await categories.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.CategoryNotExists);
        if (!category.IsActive)
            throw new DomainException(FinancialErrors.CategoryInactive);
        var type = FinancialTypeParser.ParseTransactionType(request.Type);
        if (request.ParentCategoryId.HasValue)
        {
            var parent = await categories.GetAvailableByIdAsync(request.ParentCategoryId.Value, currentUser.UserId, ct)
                ?? throw new DomainException(FinancialErrors.CategoryNotExists);
            if (parent.Id == category.Id || parent.Type != type)
                throw new DomainException(FinancialErrors.CategoryTypeMismatch);
            var available = await categories.GetAvailableAsync(currentUser.UserId, ct);
            var nextParentId = parent.ParentCategoryId;
            var visited = new HashSet<Guid> { category.Id, parent.Id };
            while (nextParentId.HasValue)
            {
                if (!visited.Add(nextParentId.Value))
                    throw new DomainException(FinancialErrors.CategoryHierarchyCycle);
                var nextParent = available.SingleOrDefault(item => item.Id == nextParentId.Value);
                if (nextParent is null)
                    break;
                nextParentId = nextParent.ParentCategoryId;
            }
        }
        if (category.Type != type && await transactions.HasCategoryTransactionsAsync(category.Id, ct))
            throw new DomainException(FinancialErrors.CategoryHasTransactions);
        category.Update(request.Name, type, request.ParentCategoryId);
        await unitOfWork.CommitAsync(ct);
        return CreateCategoryHandler.ToResponse(category);
    }
}

public sealed class DeleteCategoryHandler(ICurrentUserService currentUser, ICategoryRepository categories,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand request, CancellationToken ct)
    {
        var category = await categories.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.CategoryNotExists);
        category.Deactivate();
        await unitOfWork.CommitAsync(ct);
    }
}
