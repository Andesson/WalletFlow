using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WalletFlow.Application.Interfaces.Services;
using WalletFlow.Domain.Entities;
using WalletFlow.Infrastructure.Configuration;

namespace WalletFlow.Infrastructure.Persistence.Repositories.Authentication;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;

    [ActivatorUtilitiesConstructor]
    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string Generate(User user)
    {
        if (string.IsNullOrWhiteSpace(_options.Key) ||
            string.IsNullOrWhiteSpace(_options.Issuer) ||
            string.IsNullOrWhiteSpace(_options.Audience))
            throw new InvalidOperationException("Configuração JWT incompleta.");

        var key = _options.Key;
        var issuer = _options.Issuer;
        var audience = _options.Audience;
        var expiresInMinutes = _options.ExpiresInMinutes;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email.Value),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}