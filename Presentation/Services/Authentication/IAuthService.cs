using Presentation.Models;

namespace Presentation.Services.Authentication;

internal interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginDto login);
    Task<string> GetTokenAsync();
    void LogoutAsync();
    Task<bool> ValidationToken(string token);
    Task<bool> IsUserAuthenticated();

    public event Func<Task> AuthenticationStateChanged;
    Task<bool> WaitForAuthenticationStateChangedAsync();
    void NotifyAuthenticationStateChanged();
}
