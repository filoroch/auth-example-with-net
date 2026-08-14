using Zephyr.Auth.Example.CrossCuting.Repositories;
using Zephyr.Auth.Example.Domain.Users.Entities;

namespace Zephyr.Auth.Example.Infra.Users.Repositories;

public interface IUsersRepository : INHibernateRepository<User>
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
