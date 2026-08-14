namespace Zephyr.Auth.Example.CrossCuting;

public interface IUnitOfWork
{
    Task BeginTransaction();
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
