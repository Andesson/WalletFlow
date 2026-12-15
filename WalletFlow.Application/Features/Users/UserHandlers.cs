using MediatR;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Application.Features.Users;

public sealed class GetCurrentUserHandler(ICurrentUserService currentUser, IUserRepository users)
    : IRequestHandler<GetCurrentUserQuery, UserProfileResponse>
{
    public async Task<UserProfileResponse> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(currentUser.UserId, ct)
            ?? throw new DomainException(UserErrors.NotExists);
        return ToResponse(user);
    }

    internal static UserProfileResponse ToResponse(User user) => new(user.Id, user.Name, user.Email.Value);
}

public sealed class UpdateCurrentUserHandler(
    ICurrentUserService currentUser,
    IUserRepository users,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateCurrentUserCommand, UserProfileResponse>
{
    public async Task<UserProfileResponse> Handle(UpdateCurrentUserCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(currentUser.UserId, ct)
            ?? throw new DomainException(UserErrors.NotExists);
        var email = Email.Create(request.Email);
        var existing = await users.GetByEmailAsync(email, ct);
        if (existing is not null && existing.Id != user.Id)
            throw new DomainException(UserErrors.EmailAlreadyExists);
        user.UpdateProfile(request.Name, email);
        await unitOfWork.CommitAsync(ct);
        return GetCurrentUserHandler.ToResponse(user);
    }
}
