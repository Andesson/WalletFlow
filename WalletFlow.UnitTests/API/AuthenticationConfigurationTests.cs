using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WalletFlow.API.DependencyInjection;
using WalletFlow.Infrastructure.Configuration;

namespace WalletFlow.UnitTests.API;

public sealed class AuthenticationConfigurationTests
{
    [Theory]
    [InlineData("Jwt:Key", "", "JWT Key is required.")]
    [InlineData("Jwt:Key", "short", "JWT Key must contain at least 32 characters.")]
    [InlineData("Jwt:Issuer", "", "JWT Issuer is required.")]
    [InlineData("Jwt:Audience", "", "JWT Audience is required.")]
    [InlineData("Jwt:ExpiresInMinutes", "0", "JWT expiration must be between 1 and 1440 minutes.")]
    [InlineData("Jwt:ExpiresInMinutes", "1441", "JWT expiration must be between 1 and 1440 minutes.")]
    public void JwtOptions_RejectsInvalidConfiguration(string key, string value, string expectedMessage)
    {
        var configuration = Configuration((key, value));
        var services = new ServiceCollection();
        services.AddAuthenticationServices(configuration);
        using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() =>
            provider.GetRequiredService<IOptions<JwtOptions>>().Value);

        Assert.Contains(expectedMessage, exception.Failures);
    }

    [Fact]
    public void JwtOptions_AcceptsKeyAtMinimumLengthAndMaximumExpiration()
    {
        var configuration = Configuration(("Jwt:Key", new string('k', 32)), ("Jwt:Issuer", "issuer"),
            ("Jwt:Audience", "audience"), ("Jwt:ExpiresInMinutes", "1440"));
        var services = new ServiceCollection();
        services.AddAuthenticationServices(configuration);
        using var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<JwtOptions>>().Value;

        Assert.Equal(32, options.Key.Length);
        Assert.Equal("issuer", options.Issuer);
        Assert.Equal("audience", options.Audience);
        Assert.Equal(1440, options.ExpiresInMinutes);
    }

    private static IConfiguration Configuration(params (string Key, string Value)[] entries)
    {
        var values = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "test-signing-key-with-at-least-32-characters",
            ["Jwt:Issuer"] = "WalletFlow.Tests",
            ["Jwt:Audience"] = "WalletFlow.Tests",
            ["Jwt:ExpiresInMinutes"] = "60"
        };
        foreach (var (key, value) in entries)
            values[key] = value;
        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }
}
