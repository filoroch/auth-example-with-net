using NHibernate;
using NHibernate.Linq;

namespace Zephyr.Auth.Example.CrossCuting.Repositories;

public abstract class NHibernateRepository<TEntity>(ISession session) : INHibernateRepository<TEntity>
    where TEntity : class
{
    protected readonly ISession Session = session;

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Session.SaveAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Session.DeleteAsync(entity, cancellationToken);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
       return await Session.Query<TEntity>().ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Session.GetAsync<TEntity>(id, cancellationToken);
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Session.GetAsync<TEntity>(id, cancellationToken);
    }

    public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        return Session.UpdateAsync(entity, cancellationToken);
    }

}
