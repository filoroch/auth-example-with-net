using NHibernate;
using NHibernate.Linq;
using Zephyr.Auth.Example.CrossCuting.Repositories;
using Zephyr.Auth.Example.Domain.Users.Entities;

namespace Zephyr.Auth.Example.Infra.Users.Repositories;

public class UsersRepository(ISession session) : NHibernateRepository<User>(session), IUsersRepository
{
    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await session
            .Query<User>()
            .AnyAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await session
            .Query<User>()
            .AnyAsync(u => u.Username == username, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await session
            .Query<User>()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await session
            .Query<User>()
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }
}
