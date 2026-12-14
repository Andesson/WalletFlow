using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using WalletFlow.Infrastructure.Configuration;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.ValueObjects;
using WalletFlow.Infrastructure.Persistence.Repositories.Authentication;

namespace WalletFlow.UnitTests.API;

public sealed class JwtTokenServiceTests
{
    [Theory]
    [InlineData("", "issuer", "audience")]
    [InlineData("test-signing-key-with-at-least-32-characters", "", "audience")]
    [InlineData("test-signing-key-with-at-least-32-characters", "issuer", "")]
    public void Generate_RejectsIncompleteConfiguration(string key, string issuer, string audience)
    {
        var service = new JwtTokenService(Options.Create(new JwtOptions
        {
            Key = key,
            Issuer = issuer,
            Audience = audience,
            ExpiresInMinutes = 10
        }));
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("hash"));

        var exception = Assert.Throws<InvalidOperationException>(() => service.Generate(user));

        Assert.Equal("Configuração JWT incompleta.", exception.Message);
    }

    [Fact]
    public void Generate_IncludesIdentityClaimsAndDoesNotExposePasswordHash()
    {
        var options = Options.Create(new JwtOptions
        {
            Key = "test-signing-key-with-at-least-32-characters",
            Issuer = "WalletFlow.Tests",
            Audience = "WalletFlow.Tests",
            ExpiresInMinutes = 10
        });
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("do-not-return-this"));
        var service = new JwtTokenService(options);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(service.Generate(user));

        Assert.Equal(user.Id.ToString(), jwt.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal(user.Email.Value, jwt.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Contains(jwt.Claims, claim => claim.Type == ClaimTypes.NameIdentifier && claim.Value == user.Id.ToString());
        Assert.Equal("WalletFlow.Tests", jwt.Issuer);
        Assert.Contains("WalletFlow.Tests", jwt.Audiences);
        Assert.DoesNotContain(jwt.Claims, claim => claim.Value.Contains("do-not-return-this", StringComparison.Ordinal));
    }
}
