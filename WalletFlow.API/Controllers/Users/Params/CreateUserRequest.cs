using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.API.Controllers.Users.Params;

[ExcludeFromCodeCoverage]
public sealed record CreateUserRequest(
    string Name,
    string Email,
    string Password)
{
}