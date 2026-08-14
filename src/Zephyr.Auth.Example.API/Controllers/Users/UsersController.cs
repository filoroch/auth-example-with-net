using Microsoft.AspNetCore.Mvc;
using Zephyr.Auth.Example.Application;
using Zephyr.Auth.Example.Application.Users.DataTransfer.Requests;
using Zephyr.Auth.Example.Application.Users.Services;
using Zephyr.Auth.Example.CrossCuting.Auth.JwtToken;
using Zephyr.Auth.Example.CrossCuting.Wrappers;
using Zephyr.Auth.Example.Domain.Users.Entities;

namespace Zephyr.Auth.Example.API.Controllers.Users;

[Route("api/[controller]")]
public class UsersController(IUsersAppService usersAppService, 
                             ILogger<UsersController> logger,
                             IConfiguration config
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> SignIn()
    {
        return Ok("hello");
    }

    [HttpPost("login")]
    public async Task<ActionResult<Result<User?>>> Login([FromBody] UserLoginRequest request)
    {
        Result<User?> result = await usersAppService.LoginAsync(request);
      
        if(result is Failure<User?> failure)
            return Unauthorized(failure.ErrorMessage);

        if(result is Sucess<User?> success)
            return Ok("Login successful: " + success.Value?.Username);

        return BadRequest("An error occurred while logging in.");
    }

    [HttpPost("register")]
    public async Task<ActionResult<Result<User?>>> RegisterUser([FromBody] UserRegisterRequest request)
    {
        Result<User> result = await usersAppService.RegisterUserAsync(request);

        if(result is NotFound<User> failure)
            return NotFound(failure.error);

        if(result is Sucess<User?> success)
            return Ok("Register successful: " + success.Value?.Username);

        return BadRequest("An error occurred while registering the user.");
    }
}
