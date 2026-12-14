using WalletFlow.Infrastructure.Persistence.DbContext.DesignTime;

namespace WalletFlow.UnitTests.Infrastructure;

public sealed class AppDbContextFactoryTests
{
    [Fact]
    public void CreateDbContext_RequiresAConnectionString()
    {
        using var variables = new EnvironmentVariables();
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", null);
        Environment.SetEnvironmentVariable("DefaultConnection", null);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new AppDbContextFactory().CreateDbContext(Array.Empty<string>()));

        Assert.Equal("Configure ConnectionStrings__DefaultConnection or DefaultConnection.", exception.Message);
    }

    [Fact]
    public void CreateDbContext_UsesPrimaryConnectionStringAndConfiguredServerVersion()
    {
        using var variables = new EnvironmentVariables();
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Server=example;Database=wallet;");
        Environment.SetEnvironmentVariable("DefaultConnection", "Server=ignored;Database=ignored;");
        Environment.SetEnvironmentVariable("Database__ServerVersion", "8.0.33-mysql");

        using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

        Assert.Equal("Pomelo.EntityFrameworkCore.MySql", context.Database.ProviderName);
    }

    [Fact]
    public void CreateDbContext_FallsBackToDefaultConnectionAndDefaultServerVersion()
    {
        using var variables = new EnvironmentVariables();
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", null);
        Environment.SetEnvironmentVariable("DefaultConnection", "Server=example;Database=wallet;");
        Environment.SetEnvironmentVariable("Database__ServerVersion", null);

        using var context = new AppDbContextFactory().CreateDbContext(Array.Empty<string>());

        Assert.Equal("Pomelo.EntityFrameworkCore.MySql", context.Database.ProviderName);
    }

    private sealed class EnvironmentVariables : IDisposable
    {
        private readonly string? _primary = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        private readonly string? _fallback = Environment.GetEnvironmentVariable("DefaultConnection");
        private readonly string? _serverVersion = Environment.GetEnvironmentVariable("Database__ServerVersion");

        public void Dispose()
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", _primary);
            Environment.SetEnvironmentVariable("DefaultConnection", _fallback);
            Environment.SetEnvironmentVariable("Database__ServerVersion", _serverVersion);
        }
    }
}
