using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.ValueObjects;
using WalletFlow.Infrastructure.Persistence.Repositories.Authentication;

namespace WalletFlow.UnitTests.API;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void Generate_IncludesIdentityClaimsAndDoesNotExposePasswordHash()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-signing-key-with-at-least-32-characters",
                ["Jwt:Issuer"] = "WalletFlow.Tests",
                ["Jwt:Audience"] = "WalletFlow.Tests",
                ["Jwt:ExpiresInMinutes"] = "10"
            })
            .Build();
        var user = User.Create("Alice", Email.Create("alice@example.com"), PasswordHash.Create("do-not-return-this"));
        var service = new JwtTokenService(configuration);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(service.Generate(user));

        Assert.Equal(user.Id.ToString(), jwt.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal(user.Email.Value, jwt.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Contains(jwt.Claims, claim => claim.Type == ClaimTypes.NameIdentifier && claim.Value == user.Id.ToString());
        Assert.Equal("WalletFlow.Tests", jwt.Issuer);
        Assert.Contains("WalletFlow.Tests", jwt.Audiences);
        Assert.DoesNotContain(jwt.Claims, claim => claim.Value.Contains("do-not-return-this", StringComparison.Ordinal));
    }
}
