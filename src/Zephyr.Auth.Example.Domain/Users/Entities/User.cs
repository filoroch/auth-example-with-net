namespace Zephyr.Auth.Example.Domain.Users.Entities;

public class User
{
    public virtual Guid Id {get; protected set;}
    public virtual string Email {get; protected set;}
    public virtual string Username {get; protected set;}
    public virtual string Password {get; protected set;}
    public virtual bool IsActive {get; protected set;} = true;

    protected User() { }

    public User(string email, string username, string password)
    {
        Email = email;
        Username = username;
        Password = password;
    }

    public virtual void Deactivate()
    {
        IsActive = false;
    }
}
