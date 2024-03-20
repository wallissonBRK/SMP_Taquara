namespace Presentation.Components.Models;

public class Login
{
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public bool IsLoggingIn { get; set; }

    public Login(string user, string password)
    {
        User = user;
        Password = password;
    }

    public Login()
    {
    }
}
