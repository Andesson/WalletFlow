using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WalletFlow.Infrastructure.Persistence.DbContext.DesignTime
{
    // Design-time factory used by EF tools to create the DbContext when running migrations/updates.
    // Configure DefaultConnection or ConnectionStrings__DefaultConnection in the environment.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var connectionString =
                System.Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ??
                System.Environment.GetEnvironmentVariable("DefaultConnection")
                ?? throw new InvalidOperationException("Configure ConnectionStrings__DefaultConnection or DefaultConnection.");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            var serverVersion = ServerVersion.Parse(
                System.Environment.GetEnvironmentVariable("Database__ServerVersion") ?? "8.0.33-mysql");
            optionsBuilder.UseMySql(connectionString, serverVersion);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
