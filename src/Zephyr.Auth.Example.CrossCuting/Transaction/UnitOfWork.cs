using NHibernate;

namespace Zephyr.Auth.Example.CrossCuting.Transaction;

public class UnitOfWork(ISession session) : IUnitOfWork, IDisposable
{
    private ITransaction? _transaction;

    public async Task BeginTransaction()
    {
        if (_transaction == null || !_transaction.IsActive)
        {
            _transaction = session.BeginTransaction();
        }
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null && _transaction.IsActive)
        {
            await _transaction.CommitAsync(cancellationToken);
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null && _transaction.IsActive)
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        session.Dispose();
    }
}
