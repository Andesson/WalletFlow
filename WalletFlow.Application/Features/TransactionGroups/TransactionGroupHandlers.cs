using MediatR;
using WalletFlow.Application.Features.Transactions;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Features.TransactionGroups;

public sealed class CreateTransactionGroupHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateTransactionGroupCommand, TransactionGroupResponse>
{
    public async Task<TransactionGroupResponse> Handle(CreateTransactionGroupCommand request, CancellationToken ct)
    {
        var group = TransactionGroup.Create(currentUser.UserId, request.Name, request.Description,
            request.StartDate, request.EndDate);
        await groups.AddAsync(group, ct);
        await unitOfWork.CommitAsync(ct);
        return ToResponse(group, Array.Empty<Transaction>());
    }

    internal static TransactionGroupResponse ToResponse(TransactionGroup group,
        IReadOnlyList<Transaction> transactions)
    {
        var items = transactions.Select(transaction =>
            CreateTransactionHandler.ToResponse(transaction)).ToList();
        return new TransactionGroupResponse(group.Id, group.Name, group.Description, group.UserId,
            group.StartDate, group.EndDate, group.IsActive,
            transactions.Where(item => item.Type == TransactionType.Income).Sum(item => item.Amount),
            transactions.Where(item => item.Type == TransactionType.Expense).Sum(item => item.Amount), items);
    }
}

public sealed class GetTransactionGroupsHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    ITransactionRepository transactions) : IRequestHandler<GetTransactionGroupsQuery, IReadOnlyList<TransactionGroupResponse>>
{
    public async Task<IReadOnlyList<TransactionGroupResponse>> Handle(GetTransactionGroupsQuery request, CancellationToken ct)
    {
        var items = await groups.GetByUserIdAsync(currentUser.UserId, ct);
        var result = new List<TransactionGroupResponse>();
        foreach (var group in items)
        {
            var groupTransactions = await transactions.GetByGroupAsync(group.Id, currentUser.UserId, ct);
            result.Add(CreateTransactionGroupHandler.ToResponse(group, groupTransactions));
        }
        return result;
    }
}

public sealed class GetTransactionGroupHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    ITransactionRepository transactions) : IRequestHandler<GetTransactionGroupQuery, TransactionGroupResponse>
{
    public async Task<TransactionGroupResponse> Handle(GetTransactionGroupQuery request, CancellationToken ct)
    {
        var group = await groups.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionGroupNotExists);
        var items = await transactions.GetByGroupAsync(group.Id, currentUser.UserId, ct);
        return CreateTransactionGroupHandler.ToResponse(group, items);
    }
}

public sealed class UpdateTransactionGroupHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTransactionGroupCommand, TransactionGroupResponse>
{
    public async Task<TransactionGroupResponse> Handle(UpdateTransactionGroupCommand request, CancellationToken ct)
    {
        var group = await groups.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionGroupNotExists);
        group.Update(request.Name, request.Description, request.StartDate, request.EndDate);
        await unitOfWork.CommitAsync(ct);
        var items = await transactions.GetByGroupAsync(group.Id, currentUser.UserId, ct);
        return CreateTransactionGroupHandler.ToResponse(group, items);
    }
}

public sealed class DeactivateTransactionGroupHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    IUnitOfWork unitOfWork) : IRequestHandler<DeactivateTransactionGroupCommand>
{
    public async Task Handle(DeactivateTransactionGroupCommand request, CancellationToken ct)
    {
        var group = await groups.GetOwnedAsync(request.Id, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionGroupNotExists);
        group.Deactivate();
        await unitOfWork.CommitAsync(ct);
    }
}

public sealed class AddTransactionToGroupHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<AddTransactionToGroupCommand, TransactionGroupResponse>
{
    public async Task<TransactionGroupResponse> Handle(AddTransactionToGroupCommand request, CancellationToken ct)
    {
        var group = await groups.GetOwnedAsync(request.GroupId, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionGroupNotExists);
        if (!group.IsActive)
            throw new DomainException(FinancialErrors.TransactionGroupInactive);
        var transaction = await transactions.GetOwnedAsync(request.TransactionId, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionNotExists);
        transaction.AssignToGroup(group.Id);
        await unitOfWork.CommitAsync(ct);
        var items = await transactions.GetByGroupAsync(group.Id, currentUser.UserId, ct);
        return CreateTransactionGroupHandler.ToResponse(group, items);
    }
}

public sealed class RemoveTransactionFromGroupHandler(
    ICurrentUserService currentUser,
    ITransactionGroupRepository groups,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveTransactionFromGroupCommand>
{
    public async Task Handle(RemoveTransactionFromGroupCommand request, CancellationToken ct)
    {
        var group = await groups.GetOwnedAsync(request.GroupId, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionGroupNotExists);
        var transaction = await transactions.GetOwnedAsync(request.TransactionId, currentUser.UserId, ct)
            ?? throw new DomainException(FinancialErrors.TransactionNotExists);
        if (transaction.GroupId != group.Id)
            throw new DomainException(FinancialErrors.TransactionNotInGroup);
        transaction.RemoveFromGroup();
        await unitOfWork.CommitAsync(ct);
    }
}
