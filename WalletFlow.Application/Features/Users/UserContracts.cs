using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace WalletFlow.Application.Features.Users;

[ExcludeFromCodeCoverage]
public sealed record UserCreatedResponse(Guid Id);
[ExcludeFromCodeCoverage]
public sealed record UserProfileResponse(Guid Id, string Name, string Email);
[ExcludeFromCodeCoverage]
public sealed record GetCurrentUserQuery : IRequest<UserProfileResponse>;
[ExcludeFromCodeCoverage]
public sealed record UpdateCurrentUserCommand(string Name, string Email) : IRequest<UserProfileResponse>;
