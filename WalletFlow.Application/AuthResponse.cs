using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.Application
{
    [ExcludeFromCodeCoverage]
    public sealed record AuthResponse(
        string AccessToken);
}
