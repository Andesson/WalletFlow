using MediatR;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Features;

public sealed class CreateCategoryHandler(ICurrentUserService currentUser, ICategoryRepository categories, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCategoryCommand, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var category = Category.Create(currentUser.UserId, request.Name, FinancialTypeParser.ParseTransactionType(request.Type));
        await categories.AddAsync(category, ct);
        await unitOfWork.CommitAsync(ct);
        return ToResponse(category);
    }

    internal static CategoryResponse ToResponse(Category category) =>
        new(category.Id, category.Name, category.Type, category.IsActive);
}

public sealed class GetCategoriesHandler(ICurrentUserService currentUser, ICategoryRepository categories)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryResponse>>
{
    public async Task<IReadOnlyList<CategoryResponse>> Handle(GetCategoriesQuery request, CancellationToken ct) =>
        (await categories.GetByUserIdAsync(currentUser.UserId, ct))
            .Where(category => category.IsActive)
            .Select(CreateCategoryHandler.ToResponse)
            .ToList();
}

public sealed class GetCategoryHandler(ICurrentUserService currentUser, ICategoryRepository categories)
    : IRequestHandler<GetCategoryQuery, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(GetCategoryQuery request, CancellationToken ct)
    {
        var category = await categories.GetOwnedAsync(request.Id, currentUser.UserId, ct)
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
        if (category.Type != type && await transactions.HasCategoryTransactionsAsync(category.Id, ct))
            throw new DomainException(FinancialErrors.CategoryHasTransactions);
        category.Update(request.Name, type);
        await unitOfWork.CommitAsync(ct);
        return CreateCategoryHandler.ToResponse(category);
    }
}

public sealed class DeleteCategoryHandler(ICurrentUserService currentUser, ICategoryRepository categories, IUnitOfWork unitOfWork)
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
