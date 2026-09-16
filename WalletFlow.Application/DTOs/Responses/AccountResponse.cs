using System.Diagnostics.CodeAnalysis;

namespace WalletFlow.Application.DTOs.Responses
{
    [ExcludeFromCodeCoverage]
    public sealed record AccountResponse(
        Guid Id,
        Guid UserId,
        decimal Balance
    );
}
