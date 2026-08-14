namespace Zephyr.Auth.Example.Application.Users.DataTransfer.Requests;

public record UserRegisterRequest
{
    public string email {get; set;}
    public string username {get; set;}
    public string password {get; set;}
}
