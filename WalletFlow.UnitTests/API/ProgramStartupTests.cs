using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using WalletFlow.Infrastructure.Configuration;

namespace WalletFlow.UnitTests.API;

public sealed class ProgramStartupTests
{
    [Fact]
    public void CreateApplication_RejectsMissingMigrationAction()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => Program.CreateApplication([], null!));

        Assert.Equal("applyDatabaseMigrations", exception.ParamName);
    }

    [Theory]
    [InlineData("Development", true)]
    [InlineData("Production", false)]
    public async Task CreateApplication_ConfiguresServicesAndEnvironmentWithoutOpeningDatabase(
        string environment, bool isDevelopment)
    {
        IServiceProvider? migrationServices = null;
        var args = new[]
        {
            $"--environment={environment}",
            $"--Jwt:Key={new string('k', 32)}",
            "--Jwt:Issuer=WalletFlow.Tests",
            "--Jwt:Audience=WalletFlow.Tests",
            "--Jwt:ExpiresInMinutes=60"
        };

        await using var app = Program.CreateApplication(args, services => migrationServices = services);

        Assert.Equal(isDevelopment, app.Environment.IsDevelopment());
        Assert.Equal(environment, app.Environment.EnvironmentName);
        Assert.Same(app.Services, migrationServices);
        Assert.Equal("WalletFlow.Tests", app.Services.GetRequiredService<IOptions<JwtOptions>>().Value.Issuer);
        Assert.NotNull(app.Services.GetRequiredService<IHttpContextAccessor>());
        Assert.NotNull(app.Services.GetRequiredService<IAuthenticationSchemeProvider>());
    }
}
