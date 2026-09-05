namespace WalletFlow.API.Controllers.Users;
public sealed record CreateUserRequest(
    Guid Id,
    string Name,
    string Email);