namespace WalletFlow.Domain.Repositories;

public interface IRepository<TEntity>
    where TEntity : class
{
    Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken ct);

    Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken ct);

    Task AddAsync(
        TEntity entity,
        CancellationToken ct);

    void Update(TEntity entity);

    void Delete(TEntity entity);
}