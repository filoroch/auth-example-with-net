using Zephyr.Auth.Example.Application.Users.DataTransfer.Requests;
using Zephyr.Auth.Example.CrossCuting.Wrappers;
using Zephyr.Auth.Example.Domain.Users.Entities;

namespace Zephyr.Auth.Example.Application.Users.Services;

public interface IUsersAppService
{
    Task<Result<User?>> LoginAsync(UserLoginRequest request, CancellationToken cancellationToken = default);
    Task<Result<User>> RegisterUserAsync(UserRegisterRequest request, CancellationToken cancellationToken = default);
}
