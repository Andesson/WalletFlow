using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.API.Controllers.Auth.Params
{
    [ExcludeFromCodeCoverage]
    public sealed record AuthRequest(
        string Email,
        string Password);
}
