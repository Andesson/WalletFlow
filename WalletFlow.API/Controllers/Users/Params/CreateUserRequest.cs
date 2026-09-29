using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.API.Controllers.Users;

[ExcludeFromCodeCoverage]
public sealed record CreateUserRequest(
    string Name,
    string Email,
    string Password)
{
}