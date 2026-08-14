namespace Zephyr.Auth.Example.Application;

public record UserLoginRequest
{
    public string email {get; set;}
    public string username {get; set;}
    public string password {get; set;}
}
