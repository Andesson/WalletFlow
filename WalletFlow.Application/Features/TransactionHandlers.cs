using MediatR;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Features;

public sealed class CreateTransactionHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ICategoryRepository categories,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateTransactionCommand, TransactionResponse>
{
    public async Task<TransactionResponse> Handle(CreateTransactionCommand request, CancellationToken ct)
    {
        ValidateDate(request.Date);
        var userId = currentUser.UserId;
        var type = FinancialTypeParser.ParseTransactionType(request.Type);
        var category = await ValidateReferences(userId, request.AccountId, request.CategoryId, type, accounts, categories, ct);
        var transaction = Transaction.Create(request.Title, request.Description, request.Amount,
            type, request.Date, userId, request.AccountId, request.CategoryId, request.IsRecurring);
        await transactions.AddAsync(transaction, ct);
        await unitOfWork.CommitAsync(ct);
        return ToResponse(transaction, category.Name);
    }

    internal static async Task<Category> ValidateReferences(Guid userId, Guid accountId, Guid categoryId,
        TransactionType type, IAccountRepository accounts, ICategoryRepository categories, CancellationToken ct)
    {
        var account = await accounts.GetOwnedAsync(accountId, userId, ct)
            ?? throw new DomainException(FinancialErrors.AccountNotExists);
        if (!account.IsActive)
            throw new DomainException(FinancialErrors.AccountInactive);
        var category = await categories.GetOwnedAsync(categoryId, userId, ct)
            ?? throw new DomainException(FinancialErrors.CategoryNotExists);
        if (!category.IsActive)
            throw new DomainException(FinancialErrors.CategoryInactive);
        if (category.Type != type)
            throw new DomainException(FinancialErrors.CategoryTypeMismatch);
        return category;
    }

    internal static void ValidateDate(DateTime date)
    {
        if (date == default)
            throw new DomainException(new DomainError.ValidationError("A data da transação é obrigatória."));
        if (date > DateTime.UtcNow)
            throw new DomainException(TransactionErrors.ReleaseDateFuture);
    }

    internal static TransactionResponse ToResponse(Transaction transaction, string? categoryName = null) => new(
        transaction.Id, transaction.Title, transaction.Description ?? string.Empty, transaction.Amount,
        transaction.Type, transaction.Date, transaction.AccountId, transaction.CategoryId,
        categoryName ?? transaction.Category?.Name, transaction.IsRecurring);
}

public sealed class GetTransactionsHandler(ICurrentUserService currentUser, ITransactionRepository transactions)
    : IRequestHandler<GetTransactionsQuery, TransactionPageResponse>
{
    public async Task<TransactionPageResponse> Handle(GetTransactionsQuery request, CancellationToken ct)
    {
        if (request.From.HasValue && request.To.HasValue && request.From > request.To)
            throw new DomainException(new DomainError.ValidationError("A data inicial deve ser anterior à data final."));
        if (request.Page < 1 || request.PageSize is < 1 or > 100 || request.Page > int.MaxValue / request.PageSize)
            throw new DomainException(new DomainError.ValidationError("Página deve ser válida e pageSize deve estar entre 1 e 100."));
        TransactionType? type = request.Type.HasValue
            ? FinancialTypeParser.ParseTransactionType(request.Type.Value)
            : null;
        var page = await transactions.GetPageAsync(currentUser.UserId,
            new TransactionQuery(request.From, request.To, type, request.CategoryId,
                request.AccountId, request.Page, request.PageSize), ct);
        return new TransactionPageResponse(page.Items.Select(transaction => CreateTransactionHandler.ToResponse(transaction)).ToList(),
            request.Page, request.PageSize, page.TotalCount);
    }
}

public sealed class GetTransactionHandler(ICurrentUserService currentUser, ITransactionRepository transactions)
    : IRequestHandler<GetTransactionQuery, TransactionResponse>
{
    public async Task<TransactionResponse> Handle(GetTransactionQuery request, CancellationToken ct)
    {
        var transaction = await transactions.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionNotExists);
        return CreateTransactionHandler.ToResponse(transaction);
    }
}

public sealed class UpdateTransactionHandler(
    ICurrentUserService currentUser,
    IAccountRepository accounts,
    ICategoryRepository categories,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTransactionCommand, TransactionResponse>
{
    public async Task<TransactionResponse> Handle(UpdateTransactionCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var transaction = await transactions.GetOwnedAsync(request.Id, userId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionNotExists);
        CreateTransactionHandler.ValidateDate(request.Date);
        var type = FinancialTypeParser.ParseTransactionType(request.Type);
        var category = await CreateTransactionHandler.ValidateReferences(userId, request.AccountId,
            request.CategoryId, type, accounts, categories, ct);
        transaction.Update(request.Title, request.Description, request.Amount, type,
            request.Date, request.AccountId, request.CategoryId, request.IsRecurring);
        await unitOfWork.CommitAsync(ct);
        return CreateTransactionHandler.ToResponse(transaction, category.Name);
    }
}

public sealed class DeleteTransactionHandler(ICurrentUserService currentUser, ITransactionRepository transactions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTransactionCommand>
{
    public async Task Handle(DeleteTransactionCommand request, CancellationToken ct)
    {
        var transaction = await transactions.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionNotExists);
        transaction.Delete();
        await unitOfWork.CommitAsync(ct);
    }
}
