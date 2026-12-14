using MediatR;

namespace WalletFlow.Application.Features;

public sealed record UserCreatedResponse(Guid Id);
public sealed record UserProfileResponse(Guid Id, string Name, string Email);
public sealed record GetCurrentUserQuery : IRequest<UserProfileResponse>;
public sealed record UpdateCurrentUserCommand(string Name, string Email) : IRequest<UserProfileResponse>;
