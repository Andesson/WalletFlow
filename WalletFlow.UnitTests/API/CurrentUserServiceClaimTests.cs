using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using WalletFlow.API.DependencyInjection;

namespace WalletFlow.UnitTests.API;

public sealed class CurrentUserServiceClaimTests
{
    [Fact]
    public void UserId_FallsBackToSubjectClaim()
    {
        var expected = Guid.NewGuid();
        var context = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", expected.ToString())], "test"))
        };
        var service = new CurrentUserService(new HttpContextAccessor { HttpContext = context });

        Assert.Equal(expected, service.UserId);
    }

    [Fact]
    public void UserId_RejectsMissingHttpContext()
    {
        var service = new CurrentUserService(new HttpContextAccessor());

        var exception = Assert.Throws<UnauthorizedAccessException>(() => service.UserId);

        Assert.Equal("Não foi possível identificar o usuário autenticado.", exception.Message);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void UserId_RejectsMalformedOrEmptyIdentity(string value)
    {
        var context = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, value)], "test"))
        };
        var service = new CurrentUserService(new HttpContextAccessor { HttpContext = context });

        var exception = Assert.Throws<UnauthorizedAccessException>(() => service.UserId);

        Assert.Equal("Não foi possível identificar o usuário autenticado.", exception.Message);
    }
}
