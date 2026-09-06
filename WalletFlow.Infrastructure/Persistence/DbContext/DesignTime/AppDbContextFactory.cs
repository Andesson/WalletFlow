using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WalletFlow.Infrastructure.Persistence.DbContext.DesignTime
{
    // Design-time factory used by EF tools to create the DbContext when running migrations/updates.
    // Update the connection string below or set the environment variable "DefaultConnection" in your shell.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Try to read connection string from environment variable first
            var envConn = System.Environment.GetEnvironmentVariable("DefaultConnection");
            string connectionString = envConn ?? "Server=(localdb)\\MSSQLLocalDB;Database=WalletFlow;Trusted_Connection=True;";

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            // Do NOT use AutoDetect here because AutoDetect attempts to open a connection to detect server version
            // which can fail in environments where the DB is not reachable. Provide the server version explicitly.
            var serverVersion = ServerVersion.Parse("8.0.33-mysql");
            optionsBuilder.UseMySql(connectionString, serverVersion);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
