namespace WalletFlow.API.Controllers.Users.Params;

public sealed record CreateUserRequest(
    string Name,
    string Email,
    string Password)
{
}