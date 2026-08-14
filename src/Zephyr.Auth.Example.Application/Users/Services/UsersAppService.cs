using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Zephyr.Auth.Example.Application.Users.DataTransfer.Requests;
using Zephyr.Auth.Example.CrossCuting;
using Zephyr.Auth.Example.CrossCuting.Auth.JwtToken;
using Zephyr.Auth.Example.CrossCuting.Wrappers;
using Zephyr.Auth.Example.Domain.Users.Entities;
using Zephyr.Auth.Example.Infra.Users.Repositories;

namespace Zephyr.Auth.Example.Application.Users.Services;

public class UsersAppService(IUnitOfWork unitOfWork, 
                             IUsersRepository usersRepository,
                             IConfiguration config ) : IUsersAppService
{
    public async Task<Result<User?>> LoginAsync(UserLoginRequest request, CancellationToken cancellationToken = default)
    {
        bool result = await ValidateUserAsync(request.username, request.email, cancellationToken);

        if(result)
        {
            string token = JwtTokenService.Generate(config);
            User? user = await usersRepository.GetByUsernameAsync(request.username, cancellationToken) ?? await usersRepository.GetByEmailAsync(request.email, cancellationToken);
            return new Sucess<User?>(user);
        }
            
        return new Failure<User?>(typeof(User), "User not found or invalid credentials");
    }

    public async Task<Result<User>> RegisterUserAsync(string email, string username, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            await unitOfWork.BeginTransaction();

            var user = new User(email, username, password);
            await usersRepository.AddAsync(user, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            return new Sucess<User>(user);
        }
        catch
        {
            await unitOfWork.RollbackAsync(cancellationToken);
            return new InternalError<User>("An error occurred while registering the user.");
        }
    }

    public Task<Result<User>> RegisterUserAsync(UserRegisterRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    Task<Result<User>> IUsersAppService.RegisterUserAsync(UserRegisterRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task<bool> ValidateUserAsync(string? username, string? email, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(username))
            return await usersRepository.ExistsByUsernameAsync(username, cancellationToken);
        
        else if (!string.IsNullOrEmpty(email))
            return await usersRepository.ExistsByEmailAsync(email, cancellationToken);
        
        return false;

    }
}
