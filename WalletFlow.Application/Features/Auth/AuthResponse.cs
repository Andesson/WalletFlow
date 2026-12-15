using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.Application.Features.Auth
{
    [ExcludeFromCodeCoverage]
    public sealed record AuthResponse(
        string AccessToken);
}
