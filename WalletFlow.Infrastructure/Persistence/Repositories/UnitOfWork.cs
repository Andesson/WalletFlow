using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Infrastructure.Persistence.Configurations;
using WalletFlow.Infrastructure.Persistence.DbContext;

namespace WalletFlow.Infrastructure.Persistence.Repositories
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public async Task CommitAsync(CancellationToken ct)
        {
            try
            {
                await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException exception) when (IsEmailUniqueViolation(exception))
            {
                throw new DomainException(UserErrors.EmailAlreadyExists);
            }
        }

        private static bool IsEmailUniqueViolation(DbUpdateException exception)
        {
            return exception.GetBaseException() is MySqlException { Number: 1062 } databaseException
                && databaseException.Message.Contains(
                    UserConfiguration.EmailUniqueIndexName,
                    StringComparison.Ordinal);
        }
    }
}
