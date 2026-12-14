using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using WalletFlow.API.DependencyInjection;

namespace WalletFlow.UnitTests.Financial;

public sealed class CurrentUserServiceTests
{
    [Fact]
    public void UserId_UsesAuthenticatedNameIdentifierClaim()
    {
        var userId = Guid.NewGuid();
        var context = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "test"))
        };
        var service = new CurrentUserService(new HttpContextAccessor { HttpContext = context });

        Assert.Equal(userId, service.UserId);
    }

    [Fact]
    public void UserId_RejectsMissingIdentityClaim()
    {
        var service = new CurrentUserService(new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext()
        });

        var exception = Assert.Throws<UnauthorizedAccessException>(() => service.UserId);

        Assert.Equal("Não foi possível identificar o usuário autenticado.", exception.Message);
    }
}
